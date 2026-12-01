using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Infrastructure.Database.Repositories;
using Exam.App.Services.Dtos.Groceries;
using Exam.App.Services.Exceptions;

namespace Exam.App.Services
{
    public class GroceryService : IGroceryService
    {
        private readonly IGroceryRepository _groceryRepository;
        private readonly IMapper _mapper;
        private readonly IAnimalRepository _animalRepository;

        public GroceryService (IGroceryRepository groceryRepository, IMapper mapper, IAnimalRepository animalRepository)
        {
            _groceryRepository = groceryRepository;
            _animalRepository = animalRepository;
            _mapper = mapper;
        }

        public async Task<List<ShowGroceryTypeDto>> GetAllTypesAsync(string? name)
        {
            var groceryTypies = await _groceryRepository.GetAllTypesAsync(name);
            return _mapper.Map<List<ShowGroceryTypeDto>>(groceryTypies);
        }

        public async Task<ShowGroceryTypeDto> GetTypeByIdAsync(int id)
        {
            var groceryType = await _groceryRepository.GetTypeByIdAsync(id);

            if (groceryType == null)
                throw new NotFoundException(id);
            return _mapper.Map<ShowGroceryTypeDto>(groceryType);
        }

        public async Task<ShowGroceryTypeDto> CreateTypeAsync(CreateGroceryTypeDto dto)
        {
            var grocery = _mapper.Map<GroceryType>(dto);
            await _groceryRepository.AddTypeAsync(grocery);

            var fullyLoaded = await _groceryRepository.GetTypeByIdAsync(grocery.Id);
            return _mapper.Map<ShowGroceryTypeDto> (fullyLoaded);
        }

        public async Task<GroceryBatchesDto> GetBatchesByTypeAsync(int groceryTypeId)
        {
            var batches = await _groceryRepository.GetBatchesByTypeAsync(groceryTypeId);
            var today = DateOnly.FromDateTime(DateTime.Today);

            var notExpired = batches
                .Where(b => b.ExpirationDate >= today)
                .OrderBy(b => b.ExpirationDate)
                .ToList();

            var expired = batches
                .Where (b => b.ExpirationDate < today)
                .OrderBy(b => b.DateOfArrival)
                .ToList();

            return new GroceryBatchesDto
            {
                NotExpired = _mapper.Map<List<ShowGroceryBatchDto>>(notExpired),
                Expired = _mapper.Map<List<ShowGroceryBatchDto>>(expired)
            };
        }

        public async Task<ShowGroceryBatchDto> AddBatchAsync(CreateGroceryBatchDto dto)
        {
            var batch = _mapper.Map<GroceryBatch>(dto);
            await _groceryRepository.AddBatchAsync(batch);

            return _mapper.Map<ShowGroceryBatchDto>(batch);

        }

        public async Task<List<ShowGroceryPermissionDto>> GetAllPermissionsAsync()
        {
            var groceryPermission = await _groceryRepository.GetAllPermissionsAsync();
            return _mapper.Map<List<ShowGroceryPermissionDto>>(groceryPermission);
        }

        public async Task<ShowGroceryPermissionDto> AddPermissionAsync(CreateGroceryPermissionDto dto)
        {
            var groceryPermission = _mapper.Map<GroceryPermission>(dto);
            await _groceryRepository.AddPermissionAsync(groceryPermission);

            var fullyLoaded = await _groceryRepository.GetPermissionByIdAsync (groceryPermission.Id);
            return _mapper.Map<ShowGroceryPermissionDto>(fullyLoaded);
        }

        public async Task<List<ShowGroceryBatchDto>> GetAvailableBatchesAsync(int groceryId, double amount)
        {
            var availableBatch = await _groceryRepository.GetAvailableBatchesAsync(groceryId);

            var selected = new List<GroceryBatch>();
            double total = 0;

            foreach (var batch in availableBatch)
            {
                if (total > amount)
                    break;

                selected.Add(batch);
                total += batch.Amount;
            }

            return _mapper.Map <List<ShowGroceryBatchDto>>(selected);
        }

        public async Task<List<CageFeedingDto>> GetCagesByGroceryTypeAsync(int groceryTypeId)
        {
            var cages = await _animalRepository.GetAllCagesAsync();
            var animals = await _animalRepository.GetAnimalsInCagesAsync();
            var permissions = await _groceryRepository.GetPermissionsByTypeAsync(groceryTypeId); 
        
            return cages.Select (c=> new CageFeedingDto
            {
                Id = c.Id,
                Code = c.Code,
                Status = CalculateCageStatus(c.Id, animals, permissions)
            }).ToList();
        }

        private CageFeedingStatus CalculateCageStatus(int cageId, List<Animal> animals, List<GroceryPermission> permissions)
        {
            var speciesInCage = animals
                .Where(a => a.CageId == cageId)
                .Select(a => a.AnimalSpeciesId)
                .ToList();

            var cagePermissions = permissions
                .Where(p => speciesInCage.Contains(p.AnimalSpeciesId))
                .ToList();

            if (cagePermissions.Any(p => p.IsPreferred))
                return CageFeedingStatus.Preferred;

            if (cagePermissions.Any())
                return CageFeedingStatus.Allowed;

            return CageFeedingStatus.Forbidden;
        }

        public async Task<List<ShowGroceryBatchDto>> PlaceBatchesAsync(PlaceBatchesDto dto)
        {
            if (dto.BatchIds.Count == 0)
                throw new BadRequestException("Izaberite bar jednu seriju.");

            var batches = await _groceryRepository.GetBatchesByIdsAsync(dto.BatchIds);
            if (batches.Count != dto.BatchIds.Distinct().Count())
                throw new BadRequestException("Neka od izabranih serija ne postoji.");

            var today = DateOnly.FromDateTime(DateTime.Today);
            foreach (var batch in batches)
            {
                if (batch.CageId != null)
                    throw new BadRequestException($"Serija {batch.Code} je vec smestena u kavez.");
                if (batch.ExpirationDate < today)
                    throw new BadRequestException($"Seriji {batch.Code} je istekao rok trajanja.");
            }

            var groceryTypeId = batches[0].GroceryTypeId;
            if (batches.Any(b => b.GroceryTypeId != groceryTypeId))
                throw new BadRequestException("Sve serije moraju biti istog tipa namirnice.");

            var cages = await _animalRepository.GetAllCagesAsync();
            if (!cages.Any(c => c.Id == dto.CageId))
                throw new NotFoundException(dto.CageId);

            // iznova validiramo da kavez sadrzi zivotinje koje smeju da jedu ovu namirnicu
            var animals = await _animalRepository.GetAnimalsInCagesAsync();
            var permissions = await _groceryRepository.GetPermissionsByTypeAsync(groceryTypeId);
            if (CalculateCageStatus(dto.CageId, animals, permissions) == CageFeedingStatus.Forbidden)
                throw new BadRequestException("U kavezu nema zivotinja koje smeju da jedu ovu namirnicu.");

            var now = DateTime.UtcNow;
            foreach (var batch in batches)
            {
                batch.CageId = dto.CageId;
                batch.PlacedAt = now;
            }

            await _groceryRepository.UpdateBatchesAsync(batches);
            return _mapper.Map<List<ShowGroceryBatchDto>>(batches);
        }
    }
}
