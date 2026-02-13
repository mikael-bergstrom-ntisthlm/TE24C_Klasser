class Fireflower : Enemy
{
  public Fireflower()
  {
    Name = "Fireflower";
    Hp = 200;
  }

  public override int Attack()
  {
    Hp -= 2;
    return 40;
  }

}