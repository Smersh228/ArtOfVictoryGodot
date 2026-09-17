using System.Collections.Generic;

namespace Interaction.UI;

public interface IUI
{
	void Update(Core.Berlin.Tile_ tile, IList<ushort> squads);

	void HideTile();

	void Update(Visual.SquadData vis, Core.Berlin.Squad_ squad, LocalePackString locale);

	void HideSquad();
}
