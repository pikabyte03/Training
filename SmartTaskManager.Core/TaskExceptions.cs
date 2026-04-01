using System;

namespace SmartTaskManager.Core;

public class TaskNotFoundException : Exception
{
    public TaskNotFoundException(string msg) : base(msg) { }
}

public class InvalidTaskException : Exception
{
    public InvalidTaskException(string msg) : base(msg) { }
}