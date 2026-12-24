public class WeaponCategory
{
	public string Name { get; private set; }

	public int AnimationLayerIndex { get; private set; }

	public WeaponCategory(string name, int animationLayerIndex)
	{
		Name = name;
		AnimationLayerIndex = animationLayerIndex;
	}
}
