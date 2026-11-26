namespace Game.Core.Events
{
    /// <summary>Handler nhận event theo <c>in</c> (không copy struct).</summary>
    public delegate void EventHandlerIn<T>(in T evt) where T : struct, IEvent;
}
