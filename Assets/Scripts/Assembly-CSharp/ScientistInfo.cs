using System;
using UnityEngine;

public class ScientistInfo : LevelAction
{
	[Serializable]
	public class PlanItem
	{
		public LeverActivator lever;

		public Transform position;

		public bool HasLever
		{
			get
			{
				return lever != null;
			}
		}

		public Vector3 PositionToGoTo
		{
			get
			{
				if (lever != null)
				{
					Vector3 result = lever.transform.position;
					result.x += 0.8f;
					return result;
				}
				return position.position;
			}
		}
	}

	public class PlanTracker
	{
		private PlanItem[] plan;

		private int index;

		private int startIndex;

		private Func<int> getCounter;

		public PlanTracker(PlanItem[] plan, Func<int> getCounter)
		{
			this.plan = plan;
			startIndex = getCounter();
			index = startIndex;
			this.getCounter = getCounter;
		}

		public bool HasLever()
		{
			return index != startIndex && plan[index].HasLever;
		}

		public Vector3 PositionToGoTo()
		{
			return plan[index].PositionToGoTo;
		}

		public bool CanPushLever()
		{
			return index <= getCounter();
		}

		public void NextPlan()
		{
			index++;
		}

		public bool IsDone()
		{
			return plan.Length <= index;
		}
	}

	public PlanItem[] plan;

	private int counter;

	public PlanTracker GetPlanTracker()
	{
		return new PlanTracker(plan, () => counter);
	}

	public override void DoAction(ITrigger trigger)
	{
		counter++;
	}
}
