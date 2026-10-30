using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class PhoneLayoutTests
{
    [TestCase(1080,1920,0,0,0,0)]
    [TestCase(1080,2340,0,90,0,110)]
    [TestCase(1080,2400,0,100,0,120)]
    [TestCase(1536,2048,0,30,0,40)]
    [TestCase(1920,1080,60,20,60,20)]
    public void SafeContentStaysInsideInsetsAndMaintainsReadablePortraitWidth(int w,int h,int left,int bottom,int right,int top)
    {
        var bounds=UiPhoneLayout.CalculateSafeRect(new Vector2(w,h),Rect.MinMaxRect(left,bottom,w-right,h-top),16f/9f);
        Assert.That(bounds.xMin*w,Is.GreaterThanOrEqualTo(left-.01f));Assert.That(bounds.xMax*w,Is.LessThanOrEqualTo(w-right+.01f));
        Assert.That(bounds.yMin*h,Is.EqualTo(bottom).Within(.01f));Assert.That(bounds.yMax*h,Is.EqualTo(h-top).Within(.01f));
        Assert.That(bounds.height*h/(bounds.width*w),Is.GreaterThanOrEqualTo(16f/9f-.001f));
    }
    [Test]public void LongPhonesUseFullWidthRatherThanStretchingToReferenceHeight()
    {
        var bounds=UiPhoneLayout.CalculateSafeRect(new Vector2(1080,2400),new Rect(0,100,1080,2180),16f/9f);
        Assert.That(bounds.width,Is.EqualTo(1).Within(.0001));Assert.That(bounds.height*2400,Is.EqualTo(2180).Within(.01));
    }
}
