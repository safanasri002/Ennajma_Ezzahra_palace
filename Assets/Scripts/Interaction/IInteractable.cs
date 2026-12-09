namespace Ennejma
{
    /// <summary>
    /// Interface implémentée par tout élément interactif de la visite (clés, verrous, machmoums, fontaines).
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Texte contextuel affiché à l'écran (ex : "[E] Ramasser le Miftah al-Kadhal").</summary>
        string GetInteractionPrompt();

        /// <summary>Exécute l'action d'interaction.</summary>
        void Interact(PlayerInteractor interactor);

        /// <summary>Indique si l'objet peut être activé à ce moment.</summary>
        bool CanInteract();
    }
}
