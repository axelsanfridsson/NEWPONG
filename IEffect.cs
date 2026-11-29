// FALL 1: 
// VAD: Vi använder ett gränssnitt för att definiera en effekt som kan appliceras på spelet.
// VARFÖR: Detta gör det möjligt att skapa olika typer av effekter som kan påverka spelet på olika sätt, 
// utan att behöva ändra på själva spelkoden.
// HUR: IEffect fungerar genom att den injiceras via Game-konstruktorn som IEffect[]
// och game anropar e.ApplyEffect().

public interface IEffect
{
    public void ApplyEffect();
}