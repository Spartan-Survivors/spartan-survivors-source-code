using System.Collections.Generic;
using System.Linq;

namespace SpartanSurvivors.Shared.Components
{
    public class WeaponComponentManager
    {
        private readonly Dictionary<string, WeaponComponent> _componentsByName = new Dictionary<string, WeaponComponent>();
        private readonly Dictionary<string, WeaponComponent> _evolutionWaitingList = new Dictionary<string, WeaponComponent>();

        public void Attach(WeaponComponent component)
        {
            if (!_componentsByName.ContainsKey(component.Data.StringId))
                _componentsByName.Add(component.Data.StringId, component);
        }

        public void Attach(string parentStringId, WeaponComponent component)
        {
            if (!_componentsByName.ContainsKey(component.Data.StringId))
            {
                component.Enabled = false;
                _componentsByName.Add(component.Data.StringId, component);
                _evolutionWaitingList.Add(parentStringId, component);
            }
        }

        public bool Has(string name)
        {
            return _componentsByName.ContainsKey(name);
        }

        public bool IsEnabled(string name)
        {
            if (_componentsByName.TryGetValue(name, out var data))
                return data.Enabled;
            else
                return false;
        }

        public WeaponComponent Get(string name)
        {
            return _componentsByName[name];
        }

        public void InternalUpdate()
        {
            // Replace parent weapon by the evolution
            foreach (var item in _evolutionWaitingList)
            {
                if (_componentsByName.TryGetValue(item.Key, out var weapon) && weapon.Enabled == true && weapon.InAction == false)
                {
                    // Switch states
                    weapon.Enabled = false;
                    item.Value.Enabled = true;
                    item.Value.IsPrimary = weapon.IsPrimary;
                }
            }
        }

        public List<WeaponComponent> All()
        {
            return _componentsByName.Select(pair => pair.Value).ToList();
        }

        public int Count()
        {
            return _componentsByName.Count(x => x.Value.Enabled);
        }

        public List<WeaponComponent> AllFirstLevel()
        {
            return _componentsByName.Where(x => x.Value.Data.FirstLevel == true).Select(pair => pair.Value).ToList();
        }

        public void Remove(string name)
        {
            _componentsByName.Remove(name);
        }

        public void Clear()
        {
            _componentsByName.Clear();
        }

        public void ClearWaiting()
        {
            _evolutionWaitingList.Clear();
        }
    }
}
