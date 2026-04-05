using Android.Content;
using Android.Views;
using Android.Widget;
using System.Collections.Generic;

namespace SpartanSurvivors.Android
{
    public class MyFrameLayout : FrameLayout
    {
        public MyFrameLayout(Context context) : base(context)
        {

        }

        public override bool DispatchGenericMotionEvent(MotionEvent e)
        {
            foreach (var child in ChildViews())
            {
                child.DispatchGenericMotionEvent(e);
            }
            return true;
        }

        public override bool DispatchKeyEvent(KeyEvent e)
        {
            //if (e.Action == KeyEventActions.Down || e.Action == KeyEventActions.Up)
            //    return true;

            foreach (var child in ChildViews())
            {
                child.DispatchKeyEvent(e);
            }
            return true;
        }

        public override bool OnTouchEvent(MotionEvent ev)
        {
            foreach (var child in ChildViews())
            {
                child.OnTouchEvent(ev);
            }
            return true;
        }

        private IEnumerable<View> ChildViews()
        {
            for (int i = 0; i < ChildCount; i++)
            {
                yield return GetChildAt(i);
            }
        }
    }
}
