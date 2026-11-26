namespace CampusFind.Core.Enums;

/// <summary>Indicates whether a report describes a lost item or a found item.</summary>
public enum ItemType
{
    Lost = 1,
    Found = 2
}

/// <summary>Lifecycle status of a lost/found item report.</summary>
public enum ItemStatus
{
    Pending = 1,
    Published = 2,
    Rejected = 3,
    Claimed = 4,
    Returned = 5,
    Closed = 6
}

/// <summary>Review status of an ownership claim.</summary>
public enum ClaimStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}
