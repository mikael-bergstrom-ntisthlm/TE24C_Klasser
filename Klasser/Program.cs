Character player = new();
Fireflower fireflower = new();
Combat(player, fireflower);

// Main();

static void Main()
{
  Character p1 = new();
  Enemy e1 = new();

  Combat(p1, e1);
  Store();
  Choose();
}

static void Combat(Character player, Enemy target)
{
  MyAttack();
  target.Attack();
}

static void Store()
{

}

static void Choose()
{

}

static void EnemyAttack()
{

}

static void MyAttack()
{

}