using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool
{
    [DataContract(IsReference = true)]
    public class CustomViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetPropertyValue<T>(ref T backingStore, T value, string nameOfProperty)
        {
            if (!Equals(backingStore, value))
            {
                backingStore = value;
                RaisePropertyChanged(nameOfProperty);
                return true;
            }

            return false;
        }

        protected bool SetPropertyValue<TTarget, T>(TTarget target, Expression<Func<TTarget, T>> outExpr, T value, string nameOfProperty)
        {
            var expr = (MemberExpression)outExpr.Body;
            var propertyInfo = (PropertyInfo)expr.Member;

            if (!Equals(propertyInfo.GetValue(target), value))
            {
                propertyInfo.SetValue(target, value);
                RaisePropertyChanged(nameOfProperty);
                return true;
            }

            return false;
        }
    }
}
