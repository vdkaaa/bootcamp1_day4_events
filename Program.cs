using System;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;



namespace dia4_eventos
{
    
    class Program
    {
        #region Clases_Kata1
        public class Player
        {
            public event Action? OnJump;



            public void Jump()
            {
                OnJump?.Invoke();
            }
        }

        public class UI_Component
        {
            public void PrintMessage()
            {
                Console.WriteLine("El player salto");
            }
            public void AtackerInProgress(object? obj, DamageEventArgs e)
            {
                Console.WriteLine($"El daño fue: {e.daño}  Y el atacante fue : {e.nameAtacker}");
            }


        }
        #endregion



        #region Clases_Kata2
        

        public class DamageEventArgs(int Daño, string NameAtacker) : System.EventArgs
        {
            public int daño = Daño;
            public string? nameAtacker = NameAtacker;
        }

        public class Player_Var1
        {
            public event EventHandler<DamageEventArgs> ?OnDamageTaken;


            public void TakeDamage(int damage, string nameAtacker)
            {
                OnDamageTaken?.Invoke(this,new DamageEventArgs(damage,nameAtacker));
            }
        }
        #endregion

        
        #region Clases_Kata3

        public class Collector
        {
            public event Action<string>? OnCollectItem;


            public void MulticastAction(string action)
            {
                OnCollectItem?.Invoke(action);
            }
        }

        public class Audio
        {
            public void PlaySound(string sound)
            {
                if (sound != null)
                {
                    Console.WriteLine("Sonido reproduciendose");
                }

            }
        }
        public class ScoreSystem
        {
            public void AgregarPuntos(string puntaje)
            {

                if (puntaje == "Mucho")
                {
                    Console.WriteLine("Se agrego mucho puntaje al sistema");
                }
                else
                {
                    Console.WriteLine("Se agrego poco puntaje al sistema");
                }
            }
        }
        public class InventorySystem
        {
            List<string> items = new ();


            public void AddItem(string item)
            {
                items.Add(item);

                var countItems = items.Where(i => i !=null);

                foreach(var obj in countItems)
                {
                    Console.WriteLine(obj);
                }
            }
        }

        #endregion
        static void Main(string[] args)
        {
            #region Kata1
            Player player = new();
            UI_Component uI_ = new();

            player.OnJump += uI_.PrintMessage;
            player.Jump();
            player.OnJump -= uI_.PrintMessage;
            #endregion
        
            #region Kata2
            
            Player_Var1 player_var1 = new();

            player_var1.OnDamageTaken+= uI_.AtackerInProgress;



            player_var1.TakeDamage(22,"Pepe");
            #endregion
        
            #region Kata3
            Collector collector = new();
            Audio audio = new();
            ScoreSystem scoreSystem = new();
            InventorySystem inventorySystem = new();

            collector.OnCollectItem+=audio.PlaySound;
            collector.OnCollectItem+=scoreSystem.AgregarPuntos;
            collector.OnCollectItem+=inventorySystem.AddItem;



            collector.MulticastAction("Mucho");
            collector.MulticastAction("Poco");
            collector.MulticastAction("");

            collector.OnCollectItem-=audio.PlaySound;
            collector.OnCollectItem-=scoreSystem.AgregarPuntos;
            collector.OnCollectItem-=inventorySystem.AddItem;

            #endregion
        
            #region Kata6

            MisionControl control = new();

            AchievementSystem achievementSystem = new();

            Portal portal = new ();


            GameEvents.OnMissionCompleted += achievementSystem.UnlockNewAchievement;
            GameEvents.OnMissionCompleted += portal.NewPortalTo;

            control.FinalizarMision();

            GameEvents.OnMissionCompleted -= achievementSystem.UnlockNewAchievement;
            GameEvents.OnMissionCompleted -= portal.NewPortalTo;


            #endregion
        
            #region Kata7

            HealthSystem healthSystem = new HealthSystem(100f,100f);
            UISystem uISystem = new();
            healthSystem.OnHealthChanged += uISystem.HUDLifebar;
            healthSystem.OnDeath += uISystem.DeathMessage;



            healthSystem.TakeDamage(20f);
            healthSystem.TakeDamage(30f);
            healthSystem.Heal(20f);
            healthSystem.TakeDamage(80f);


            healthSystem.OnHealthChanged -= uISystem.HUDLifebar;
            healthSystem.OnDeath -= uISystem.DeathMessage;
            #endregion


            #region Mini_Challenge

            PlayerInteractor playerInteractor = new();
            Door door = new();
            Chest chest = new();
            SignalLogger signalLogger = new();
            playerInteractor.OnInteract+= door.OpenDoor;
            playerInteractor.OnInteract+= chest.OpenChest;
            playerInteractor.OnInteract+= signalLogger.PrintLogs;

            playerInteractor.Interact();

            playerInteractor.OnInteract-= door.OpenDoor;
            playerInteractor.OnInteract-= chest.OpenChest;
            playerInteractor.OnInteract-= signalLogger.PrintLogs;

            #endregion
        }





    }

    #region Clases_Kata6
    public static class GameEvents
    {
    public static event Action? OnMissionCompleted;

    // 2. EL GATILLO (Lo que llama MissionControl)
    public static void TriggerMissionCompleted()
    {
        // Como estamos "dentro" de la clase, aquí SÍ tenemos permiso de usar Invoke
        OnMissionCompleted?.Invoke();
    }

    }

    public class MisionControl
    {
        public void FinalizarMision()
        {
            //Jalamos gatillo para finalizar la mision dentro del GameEvents invokandolo alla
            GameEvents.TriggerMissionCompleted();
        }
    }


    public class AchievementSystem
    {
        public void UnlockNewAchievement()
        {
            Console.WriteLine("Se ha desbloqueado un nuevo logro");
        }
    }

    public class Portal
    {
        public void NewPortalTo()
        {
            Console.WriteLine("Se abrio el portal hacia el nuevo nivel");
        }
    }

    #endregion

    #region Clases_Kata7

    public class HealthSystem (float MaxHealth , float CurrentHealth)
    {
        private float _maxhealth = MaxHealth;

        private float _currentHealth = CurrentHealth;

        // Propiedad útil para saber si está muerto sin esperar evento
        public bool IsDead => _currentHealth <= 0;

        public event Action<float, float>? OnHealthChanged;

        public event Action? OnDeath;

        public void TakeDamage( float damage)
        {
            _currentHealth-=damage;
            if (_currentHealth < 0) _currentHealth = 0; // Clamping (Tope)
            if (!IsDead)
            {
            OnHealthChanged?.Invoke(_currentHealth,_maxhealth);
            }
            if (_currentHealth <= 0)
            {
                OnDeath?.Invoke();
            }
        }

        public void Heal(float healthPoints)
        {
            if(healthPoints + _currentHealth > _maxhealth)
            {
                _currentHealth = _maxhealth;
            }
            else
            {
                _currentHealth+=healthPoints;
            }
            OnHealthChanged?.Invoke(_currentHealth,_maxhealth);
        }
    }


    public class UISystem
    {
        
        public void HUDLifebar(float currenthealth, float maxhealth)
        {
            Console.WriteLine($" La vida del player es {currenthealth/maxhealth} ");
        }

        public void DeathMessage()
        {
            Console.WriteLine("El player ha muerto");
        }

    }
    #endregion

    #region Clases_Mini_Challenge 

    public class PlayerInteractor
    {
        public event Action? OnInteract;
        public void Interact()
        {
            OnInteract?.Invoke();
        }
    }

    public class Door
    {
        public void OpenDoor()
        {
            Console.WriteLine("La puerta se abrio");
        }
    }

    public class Chest
    {
        public void OpenChest()
        {
            Console.WriteLine("El Cofre se abrio");
        }
    }
    public class SignalLogger
    {
        public void PrintLogs()
        {
            Console.WriteLine("Logs_all");
        }
    }

     


    #endregion
}