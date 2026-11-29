using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos.Groceries;
using Exam.App.Services.Exceptions;

namespace Exam.App.Services
{
    public class GroceryService : IGroceryService
    {
        private readonly IGroceryRepository _groceryRepository;
        private readonly IMapper _mapper;

        public GroceryService (IGroceryRepository groceryRepository, IMapper mapper)
        {
            _groceryRepository = groceryRepository;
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
    }
}
