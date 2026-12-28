// Algo que el jugador puede usar con la E cuando lo mira de cerca.
public interface IUsable
{
	// Lo que dice el cartelito del centro de la pantalla.
	string Aviso(bool ingles);

	void Usar(PlayerController jugador);
}
