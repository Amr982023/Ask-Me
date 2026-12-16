namespace AskMe.Domain.Common;

// One page of results plus the total number of matching rows (before paging).
public sealed record PagedList<T>(IReadOnlyList<T> Items, int TotalCount);
