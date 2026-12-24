using UnityEngine;

public interface IComponentTrigger : ITrigger
{
	Component TriggeringComponent { get; }
}
