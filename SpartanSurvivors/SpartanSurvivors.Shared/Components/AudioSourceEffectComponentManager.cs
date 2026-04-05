using System.Collections.Generic;
using System.Linq;

namespace SpartanSurvivors.Shared.Components
{
    public class AudioSourceEffectComponentManager
    {
        private readonly Dictionary<string, AudioSourceEffectComponent> _componentsByName = new Dictionary<string, AudioSourceEffectComponent>();

        public void Attach(AudioSourceEffectComponent component)
        {
            if (!_componentsByName.ContainsKey(component.Name))
            {
                _componentsByName.Add(component.Name, component);
            }
        }

        public bool Has(string name)
        {
            return _componentsByName.ContainsKey(name);
        }

        public AudioSourceEffectComponent? Get(string name)
        {
            return _componentsByName[name];
        }

        public List<AudioSourceEffectComponent> All()
        {
            return _componentsByName.Select(pair => pair.Value).ToList();
        }

        public void Remove(string name)
        {
            _componentsByName.Remove(name);
        }
    }
}
