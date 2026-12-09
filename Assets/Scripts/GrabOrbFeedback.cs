using UnityEngine;

public class GrabEnergyFeedback : MonoBehaviour
{
    [SerializeField] private ParticleSystem grabEnergy;

    [SerializeField] private Color idleColor = 
        new Color(0.65f, 0.33f, 1f);

    [SerializeField] private Color hoverColor = Color.cyan;
    [SerializeField] private Color grabbedColor = Color.white;

    public void OnIdle()
    {
        SetColor(idleColor);
    }

    public void OnHover()
    {
        SetColor(hoverColor);
    }

    public void OnGrabbed()
    {
        SetColor(grabbedColor);
    }

    private void SetColor(Color color)
    {
        if (grabEnergy == null) return;

        var main = grabEnergy.main;
        main.startColor = color;

        // Update existing particles immediately.
        var particles = new ParticleSystem.Particle[
            grabEnergy.particleCount];

        int count = grabEnergy.GetParticles(particles);

        for (int i = 0; i < count; i++)
        {
            particles[i].startColor = color;
        }

        grabEnergy.SetParticles(particles, count);
    }
}