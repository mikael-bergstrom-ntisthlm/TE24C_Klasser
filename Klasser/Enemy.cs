public class Enemy
{
  public int Hp;
  public string Name;
  protected int MaxDamage;

  public Enemy()
  {
    Name = "Goomba";
    Hp = 100;
    MaxDamage = 20;
  }

  public virtual int Attack()
  {
    return Random.Shared.Next(MaxDamage);
  }
}