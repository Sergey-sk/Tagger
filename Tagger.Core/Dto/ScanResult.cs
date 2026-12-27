namespace Tagger.Core.Dto
{
    public readonly record struct ScanResult(int NewOrModifiedCount, int DeletedCount)
    {
        public bool HasChanges => NewOrModifiedCount > 0 || DeletedCount > 0;
    }
}
