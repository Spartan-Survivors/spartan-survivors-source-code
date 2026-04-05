using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class XPOrbRange
    {
        [DataMember(Order = 0)]
        public int Range { get; set; }

        [DataMember(Order = 1)]
        public string Sprite { get; set; }

        public XPOrbRange()
        {
            Range = 0;
            Sprite = string.Empty;
        }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class XPOrb : CustomViewModel
    {
        [DataMember(Name = "HitboxX", Order = 0)]
        private float _hitboxX = 0;
        public float HitboxX
        {
            get => _hitboxX;
            set
            {
                SetPropertyValue(ref _hitboxX, value, nameof(HitboxX));
            }
        }

        [DataMember(Name = "HitboxY", Order = 1)]
        private float _hitboxY = 0;
        public float HitboxY
        {
            get => _hitboxY;
            set
            {
                SetPropertyValue(ref _hitboxY, value, nameof(HitboxY));
            }
        }

        [DataMember(Name = "MergedHitboxX", Order = 2)]
        private float _mergedHitboxX = 0;
        public float MergedHitboxX
        {
            get => _mergedHitboxX;
            set
            {
                SetPropertyValue(ref _mergedHitboxX, value, nameof(MergedHitboxX));
            }
        }

        [DataMember(Name = "MergedHitboxY", Order = 3)]
        private float _mergedHitboxY = 0;
        public float MergedHitboxY
        {
            get => _mergedHitboxY;
            set
            {
                SetPropertyValue(ref _mergedHitboxY, value, nameof(MergedHitboxY));
            }
        }

        [DataMember(Name = "XPRange", Order = 4)]
        private ObservableCollection<XPOrbRange> _xpRange;
        public ObservableCollection<XPOrbRange> XPRange
        {
            get => _xpRange;
            set
            {
                SetPropertyValue(ref _xpRange, value, nameof(XPRange));
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (XPRange == null)
                XPRange = new ObservableCollection<XPOrbRange>();
            RaisePropertyChanged(nameof(XPRange));
            XPRange.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(XPRange));
        }

        public XPOrb()
        {
            XPRange = new ObservableCollection<XPOrbRange>();
        }
    }
}
