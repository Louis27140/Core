using UnityEngine;

namespace Louis.Core.Input
{
    /// <summary>
    /// Classe de base abstraite pour les définitions d'input
    /// Trouve automatiquement la source d'input via le singleton
    /// </summary>
    [System.Serializable]
    public abstract class InputDefinition
    {
        /// <summary>
        /// Delegate pour enregistrer un InputDefinition auprès du système de callbacks
        /// Assigné par XRInputRouter au démarrage
        /// </summary>
        public static System.Action<InputDefinition> OnRegister;
        
        /// <summary>
        /// Delegate pour désenregistrer un InputDefinition
        /// </summary>
        public static System.Action<InputDefinition> OnUnregister;

        [SerializeField] private string inputName;
        [SerializeField] private InputType inputType;
        
        [Header("Conflict Resolution")]
        [Tooltip("Priorité de cet input pour la résolution des conflits")]
        [SerializeField] private InputPriority priority = InputPriority.Normal;

        [Tooltip("Contextes où cet input est ACTIF. Par défaut = Everything (actif partout).")]
        [InputContextMask]
        [SerializeField] private int contextMask = -1; // -1 = Everything = actif dans tous les contextes

        public string InputName => inputName;
        public InputType InputType => inputType;
        public InputPriority Priority => priority;
        public int ContextMask => contextMask;

        protected InputDefinition() { }

        protected InputDefinition(string inputName, InputType inputType, InputPriority priority = InputPriority.Normal)
        {
            this.inputName = inputName;
            this.inputType = inputType;
            this.priority = priority;
        }

        /// <summary>
        /// Récupère la source d'input active
        /// Cherche automatiquement parmi tous les MonoBehaviour qui implémentent IInputSource
        /// </summary>
        protected IInputSource GetSource()
        {
            // Chercher tous les IInputSource actifs dans la scène
            var allSources = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(UnityEngine.FindObjectsSortMode.None);
            foreach (var obj in allSources)
            {
                if (obj is IInputSource source && source.IsActive)
                {
                    return source;
                }
            }

            return null;
        }

        /// <summary>
        /// Vérifie si cet input peut être lu dans le contexte actuel
        /// Prend en compte le masque de contextes et les conflits d'input
        /// </summary>
        protected bool CanReadInput(int channel)
        {
            // 1. Vérifier le contexte
            if (!IsContextValid())
            {
                return false; // Bloqué par contexte
            }

            // 2. Vérifier les conflits via le resolver
            if (InputConflictResolver.HasResolver)
            {
                string inputKey = InputConflictResolver.Current.GetInputKey(inputName, channel);
                return InputConflictResolver.Current.CanRead(inputKey, priority);
            }

            return true;
        }

        /// <summary>
        /// Vérifie si le contexte actuel du stack est compatible avec le masque de cet input
        /// </summary>
        private bool IsContextValid()
        {
            // Si aucun système de contexte configuré, toujours valide
            if (OnCheckContext == null)
                return true;

            // Déléguer la vérification à XRInputRouter
            return OnCheckContext.Invoke(contextMask);
        }
        
        /// <summary>
        /// Debug: Retourne l'état actuel de cet input pour diagnostic
        /// </summary>
        public string GetDebugState()
        {
            bool hasCheckContext = OnCheckContext != null;
            bool contextValid = hasCheckContext ? OnCheckContext.Invoke(contextMask) : true;
            bool hasResolver = InputConflictResolver.HasResolver;
            
            return $"[{GetType().Name}] '{inputName}'\n" +
                   $"  - ContextMask: 0b{System.Convert.ToString(contextMask, 2).PadLeft(8, '0')} ({contextMask})\n" +
                   $"  - OnCheckContext: {(hasCheckContext ? "SET" : "NULL")}\n" +
                   $"  - ContextValid: {contextValid}\n" +
                   $"  - Priority: {priority}\n" +
                   $"  - HasResolver: {hasResolver}";
        }

        /// <summary>
        /// Delegate pour vérifier si un masque de contexte est compatible avec le contexte actuel
        /// Assigné par XRInputRouter au démarrage
        /// </summary>
        public static System.Func<int, bool> OnCheckContext;

        /// <summary>
        /// Convertit cette InputDefinition en InputBinding pour usage avec XRInputManager
        /// Utile pour gérer les priorités ou changer de binding à l'avenir
        /// </summary>
        public InputBinding ToBinding(int channel = 0) => new InputBinding(InputName, InputType, channel);
    }

    /// <summary>
    /// Définition d'input pour valeurs float (ex: Trigger, Grip)
    /// </summary>
    [System.Serializable]
    public class FloatInputDefinition : InputDefinition
    {
        private event System.Action<float> _onValueChanged;
        private event System.Action _onPressed;
        private event System.Action _onReleased;
        private bool isRegistered = false;

        /// <summary>Invoqué quand la valeur change (si contexte/priorité valides)</summary>
        public event System.Action<float> OnValueChanged
        {
            add { _onValueChanged += value; TryRegister(); }
            remove { _onValueChanged -= value; TryUnregister(); }
        }
        
        /// <summary>Invoqué quand la valeur dépasse un seuil (0.5 par défaut)</summary>
        public event System.Action OnPressed
        {
            add { _onPressed += value; TryRegister(); }
            remove { _onPressed -= value; TryUnregister(); }
        }
        
        /// <summary>Invoqué quand la valeur redescend sous le seuil</summary>
        public event System.Action OnReleased
        {
            add { _onReleased += value; TryRegister(); }
            remove { _onReleased -= value; TryUnregister(); }
        }

        private void TryRegister()
        {
            if (!isRegistered)
            {
                OnRegister?.Invoke(this);
                isRegistered = true;
            }
        }

        private void TryUnregister()
        {
            if (isRegistered && _onValueChanged == null && _onPressed == null && _onReleased == null)
            {
                OnUnregister?.Invoke(this);
                isRegistered = false;
            }
        }

        private float lastValue = 0f;
        private bool wasPressed = false;
        private float pressThreshold = 0.5f;
        
        /// <summary>Channel configuré pour cet input (0=Left, 1=Right)</summary>
        public int Channel { get; private set; } = 0;

        public FloatInputDefinition() : base() { }

        public FloatInputDefinition(string inputName, InputPriority priority = InputPriority.Normal, float pressThreshold = 0.5f)
            : base(inputName, InputType.Float, priority)
        {
            this.pressThreshold = pressThreshold;
        }

        /// <summary>
        /// Définit le channel (main) pour cet input (0=Left, 1=Right)
        /// </summary>
        public void SetChannel(int channel)
        {
            Channel = channel;
        }

        /// <summary>
        /// Lit la valeur float de cet input
        /// Claim automatiquement l'input avec la priorité configurée et vérifie les contextes
        /// </summary>
        /// <param name="channel">Channel/Main (0=Left, 1=Right pour XR). Par défaut 0.</param>
        public float GetValue(int channel = 0)
        {
            var source = GetSource();
            if (source == null)
            {
                Debug.LogWarning($"[FloatInputDefinition] No active input source found for '{InputName}'");
                return 0f;
            }

            // Claim automatiquement avec la priorité configurée
            if (InputConflictResolver.HasResolver)
            {
                string inputKey = InputConflictResolver.Current.GetInputKey(InputName, channel);
                InputConflictResolver.Current.TryClaimInput(inputKey, Priority, this);
            }

            if (!CanReadInput(channel))
            {
                return 0f; // Bloqué par contexte ou conflit de priorité supérieure
            }

            return source.ReadFloat(InputName, channel);
        }

        /// <summary>
        /// Met à jour l'input et déclenche les callbacks si nécessaire
        /// Appelé automatiquement par XRInputRouter (ou autre IInputSource)
        /// </summary>
        public void UpdateCallbacks(int channel = 0)
        {
            float currentValue = GetValue(channel);
            
            // OnValueChanged
            if (Mathf.Abs(currentValue - lastValue) > 0.001f)
            {
                _onValueChanged?.Invoke(currentValue);
            }
            
            // OnPressed / OnReleased
            bool isPressed = currentValue >= pressThreshold;
            if (isPressed && !wasPressed)
            {
                _onPressed?.Invoke();
            }
            else if (!isPressed && wasPressed)
            {
                _onReleased?.Invoke();
            }
            
            lastValue = currentValue;
            wasPressed = isPressed;
        }
        
        /// <summary>
        /// Retourne true si cet InputDefinition a des callbacks enregistrés
        /// </summary>
        public bool HasCallbacks => _onValueChanged != null || _onPressed != null || _onReleased != null;
    }

    /// <summary>
    /// Définition d'input pour valeurs Vector2 (ex: Thumbstick, Touchpad)
    /// </summary>
    [System.Serializable]
    public class Vector2InputDefinition : InputDefinition
    {
        private event System.Action<Vector2> _onValueChanged;
        private bool isRegistered = false;

        /// <summary>Invoqué quand la valeur change (si contexte/priorité valides)</summary>
        public event System.Action<Vector2> OnValueChanged
        {
            add { _onValueChanged += value; TryRegister(); }
            remove { _onValueChanged -= value; TryUnregister(); }
        }

        private void TryRegister()
        {
            if (!isRegistered)
            {
                OnRegister?.Invoke(this);
                isRegistered = true;
            }
        }

        private void TryUnregister()
        {
            if (isRegistered && _onValueChanged == null)
            {
                OnUnregister?.Invoke(this);
                isRegistered = false;
            }
        }
        
        private Vector2 lastValue = Vector2.zero;
        
        /// <summary>Channel configuré pour cet input (0=Left, 1=Right)</summary>
        public int Channel { get; private set; } = 0;

        public Vector2InputDefinition() : base() { }

        public Vector2InputDefinition(string inputName, InputPriority priority = InputPriority.Normal)
            : base(inputName, InputType.Vector2, priority)
        {
        }

        /// <summary>
        /// Définit le channel (main) pour cet input (0=Left, 1=Right)
        /// </summary>
        public void SetChannel(int channel)
        {
            Channel = channel;
        }

        /// <summary>
        /// Lit la valeur Vector2 de cet input
        /// Claim automatiquement l'input avec la priorité configurée et vérifie les contextes
        /// </summary>
        /// <param name="channel">Channel/Main (0=Left, 1=Right pour XR). Par défaut 0.</param>
        public Vector2 GetValue(int channel = 0)
        {
            var source = GetSource();
            if (source == null)
            {
                Debug.LogWarning($"[Vector2InputDefinition] No active input source found for '{InputName}'");
                return Vector2.zero;
            }

            // Claim automatiquement avec la priorité configurée
            if (InputConflictResolver.HasResolver)
            {
                string inputKey = InputConflictResolver.Current.GetInputKey(InputName, channel);
                InputConflictResolver.Current.TryClaimInput(inputKey, Priority, this);
            }

            if (!CanReadInput(channel))
            {
                Debug.LogWarning($"[Vector2InputDefinition] '{InputName}' blocked by context or conflict resolver");
                return Vector2.zero; // Bloqué par contexte ou conflit de priorité supérieure
            }

            return source.ReadVector2(InputName, channel);
        }

        /// <summary>
        /// Met à jour l'input et déclenche les callbacks si nécessaire
        /// Appelé automatiquement par XRInputRouter (ou autre IInputSource)
        /// </summary>
        public void UpdateCallbacks(int channel = 0)
        {
            Vector2 currentValue = GetValue(channel);
            
            if (Vector2.Distance(currentValue, lastValue) > 0.001f)
            {
                _onValueChanged?.Invoke(currentValue);
            }
            
            lastValue = currentValue;
        }
        
        /// <summary>
        /// Retourne true si cet InputDefinition a des callbacks enregistrés
        /// </summary>
        public bool HasCallbacks => _onValueChanged != null;
    }

    /// <summary>
    /// Définition d'input pour valeurs bool (ex: Primary, Secondary, ThumbstickClick)
    /// </summary>
    [System.Serializable]
    public class BoolInputDefinition : InputDefinition
    {
        private event System.Action _onPressed;
        private event System.Action _onReleased;
        private event System.Action<bool> _onValueChanged;
        private bool isRegistered = false;

        /// <summary>Invoqué quand le bouton est pressé (False → True)</summary>
        public event System.Action OnPressed
        {
            add { _onPressed += value; TryRegister(); }
            remove { _onPressed -= value; TryUnregister(); }
        }
        
        /// <summary>Invoqué quand le bouton est relâché (True → False)</summary>
        public event System.Action OnReleased
        {
            add { _onReleased += value; TryRegister(); }
            remove { _onReleased -= value; TryUnregister(); }
        }
        
        /// <summary>Invoqué quand l'état change</summary>
        public event System.Action<bool> OnValueChanged
        {
            add { _onValueChanged += value; TryRegister(); }
            remove { _onValueChanged -= value; TryUnregister(); }
        }

        private void TryRegister()
        {
            if (!isRegistered)
            {
                OnRegister?.Invoke(this);
                isRegistered = true;
            }
        }

        private void TryUnregister()
        {
            if (isRegistered && _onPressed == null && _onReleased == null && _onValueChanged == null)
            {
                OnUnregister?.Invoke(this);
                isRegistered = false;
            }
        }

        private bool lastValue = false;
        
        /// <summary>Channel configuré pour cet input (0=Left, 1=Right)</summary>
        public int Channel { get; private set; } = 0;

        public BoolInputDefinition() : base() { }

        public BoolInputDefinition(string inputName, InputPriority priority = InputPriority.Normal)
            : base(inputName, InputType.Bool, priority)
        {
        }

        /// <summary>
        /// Définit le channel (main) pour cet input (0=Left, 1=Right)
        /// </summary>
        public void SetChannel(int channel)
        {
            Channel = channel;
        }

        /// <summary>
        /// Lit l'état bool de cet input
        /// Claim automatiquement l'input avec la priorité configurée et vérifie les contextes
        /// </summary>
        /// <param name="channel">Channel/Main (0=Left, 1=Right pour XR). Par défaut 0.</param>
        public bool GetValue(int channel = 0)
        {
            var source = GetSource();
            if (source == null)
            {
                Debug.LogWarning($"[BoolInputDefinition] No active input source found for '{InputName}'");
                return false;
            }

            // Claim automatiquement avec la priorité configurée
            if (InputConflictResolver.HasResolver)
            {
                string inputKey = InputConflictResolver.Current.GetInputKey(InputName, channel);
                InputConflictResolver.Current.TryClaimInput(inputKey, Priority, this);
            }

            if (!CanReadInput(channel))
            {
                Debug.LogWarning($"[BoolInputDefinition] '{InputName}' blocked by context or conflict resolver");
                return false; // Bloqué par contexte ou conflit de priorité supérieure
            }

            return source.ReadBool(InputName, channel);
        }

        /// <summary>
        /// Met à jour l'input et déclenche les callbacks si nécessaire
        /// Appelé automatiquement par XRInputRouter (ou autre IInputSource)
        /// </summary>
        public void UpdateCallbacks(int channel = 0)
        {
            bool currentValue = GetValue(channel);
            
            if (currentValue != lastValue)
            {
                _onValueChanged?.Invoke(currentValue);
                
                if (currentValue)
                {
                    _onPressed?.Invoke();
                }
                else
                {
                    _onReleased?.Invoke();
                }
            }
            
            lastValue = currentValue;
        }
        
        /// <summary>
        /// Retourne true si cet InputDefinition a des callbacks enregistrés
        /// </summary>
        public bool HasCallbacks => _onPressed != null || _onReleased != null || _onValueChanged != null;
    }
}
