namespace Exam.App.Domain
{
    public class GroceryPermission
    {
        public int Id { get; set; }
        public int GroceryTypeId { get; set; }
        public GroceryType GroceryType { get; set; } = null!;

        public int AnimalSpeciesId { get; set; }
        public AnimalSpecies AnimalSpecies { get; set; } = null!;
        public bool IsPreferred { get; set; }

        // GroceryPermission = veza izmedju vrste zivotinje i tipa namirnice (vise-na-vise sa dodatnim podatkom IsPreferred).
        //
        // Primer redova u tabeli:
        // Id | AnimalSpeciesId | GroceryTypeId | IsPreferred
        // 1  | 1 (Lav)         | 5 (Meso)      | true   - pozeljno
        // 2  | 1 (Lav)         | 6 (Piletina)  | false  - sme, ako nema pozeljnih na lageru
        // 3  | 5 (Zebra)       | 7 (Sargarepa) | true
        // 4  | 4 (Zirafa)      | 7 (Sargarepa) | true
        //
        // - Svaki GroceryPermission ima JEDAN AnimalSpeciesId i JEDAN GroceryTypeId.
        // - Jedna vrsta (npr. Lav) se pojavljuje u VISE redova, i jedan tip namirnice (npr. Sargarepa) u VISE redova.
        // - Zato je GroceryPermission strana "vise" u obe veze i drzi oba strana kljuca.
        // - Ako za par (vrsta, namirnica) NEMA reda -> ta vrsta NE SME da jede tu namirnicu.
    }
}
