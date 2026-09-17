namespace Interaction.Import.Orders;

public enum Order : byte
{
	// 1
	Defense,
	// 2
	FireForSupression,
	// 3
	Fire,
	Smoke,
	ArtilleryFireRedirection,
	// 4
	Storming,
	FireReply,
	Interception,
	Desant,
	Снабжение,
	AviaExploration,
	AviaExcort,
	AviaPatrol,
	// 5
	PowerfulAtack,
	Attack,
	// 6
	Ambush,
	// 7
	// свертывание (указаны ужаденными в правилах)
	// развертывание
	SectorChange,
	Collection,
	//8
	Wait,
	Move,
	BattleMove,
	ShootInMove
}
