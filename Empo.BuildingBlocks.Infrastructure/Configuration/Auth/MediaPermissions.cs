namespace Empo.BuildingBlocks.Infrastructure.Configuration.Auth;

public class MediaPermissions
{
    #region Feed & Posts
    public const string PostPost = "Post.Post";
    public const string PostModerate = "Post.Moderate";
    #endregion

    #region Employee Documents
    public const string DocumentSelf = "Document.Self";
    public const string DocumentManage = "Document.Manage";
    #endregion
}
