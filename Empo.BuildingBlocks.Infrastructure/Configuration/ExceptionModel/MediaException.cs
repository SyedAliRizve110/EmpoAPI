namespace Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;

public class MediaTypeException : AppException
{
    public MediaTypeException(string message)
        : base(message, System.Net.HttpStatusCode.UnsupportedMediaType, "UNSUPPORTED_MEDIA_TYPE")
    { }
}

public class MediaNotFoundException : AppException
{
    public MediaNotFoundException(string message)
        : base(message, System.Net.HttpStatusCode.NotFound, "NO_TEXT_OR_MEDIA_FOUND")
    { }
}

public class MediaCountException : AppException
{
    public MediaCountException(string message)
        : base(message, System.Net.HttpStatusCode.BadRequest, "MEDIA_COUNT_EXCEEDED")
    { }
}
public class MediaSizeException : AppException
{
    public MediaSizeException(string message)
        : base(message, System.Net.HttpStatusCode.RequestEntityTooLarge, "MEDIA_SIZE_EXCEEDED")
    { }
}