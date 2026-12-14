// Services/HoraireService.cs
namespace JacksonBusinessCenter.Services;

public class HoraireService
{
    public TimeOnly HeureOuverture { get; } = new TimeOnly(8, 0);   // 8H00 Bujumbura — Lundi-Vendredi
    public TimeOnly HeureFermeture { get; } = new TimeOnly(18, 30); // 18H30 Bujumbura — Abandi bose

    // 🆕 GUSA : Amasaha mashasha
    public TimeOnly HeureOuvertureSamedi { get; } = new TimeOnly(10, 0);  // Samedi : 10H00
    public TimeOnly HeureFermetureCaissier { get; } = new TimeOnly(19, 0); // Caissier : 19H00

    // 🆕 GUSA : Isaha ya Bujumbura (UTC+2) - ntiyegamiye kuri serveur
    public DateTime MaintenantBujumbura()
    {
        try
        {
            TimeZoneInfo tz;
            try
            {
                tz = TimeZoneInfo.FindSystemTimeZoneById("Central Africa Standard Time");
            }
            catch
            {
                tz = TimeZoneInfo.FindSystemTimeZoneById("Africa/Bujumbura");
            }
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
        }
        catch
        {
            return DateTime.UtcNow.AddHours(2);
        }
    }

    // Ancien appel sans role — igumyeho kugira code ya kera ntimene : ifata 18H30
    public bool EstOuvert(DateTime maintenant)
    {
        return EstOuvert(maintenant, "");
    }

    // Nouveau : amasaha avana na role + umusi
    public bool EstOuvert(DateTime maintenant, string? role)
    {
        // 4. DIMANCHE : ifungwa burundu kuri bose — kiretse Admin (HoraireGuard yamaze kumusubiza)
        if (maintenant.DayOfWeek == DayOfWeek.Sunday) return false;

        // 3. SAMEDI : ifunguka 10H00 | LUNDI-VENDREDI : 08H00
        var heureOuverture = (maintenant.DayOfWeek == DayOfWeek.Saturday)
            ? HeureOuvertureSamedi
            : HeureOuverture;

        // 1. CAISSIER : 19H00 | 2. ABANDI BOSE : 18H30
        var r = (role ?? "").Trim().ToUpperInvariant();
        var heureFermeture = (r == "CAISSIER") ? HeureFermetureCaissier : HeureFermeture;

        var heure = TimeOnly.FromDateTime(maintenant);
        return heure >= heureOuverture && heure < heureFermeture;
    }

    public bool EstOuvertBujumbura()
    {
        return EstOuvert(MaintenantBujumbura());
    }

    // 🆕 GUSA : version na role — niyo HoraireGuard ikoresha
    public bool EstOuvertBujumbura(string? role)
    {
        return EstOuvert(MaintenantBujumbura(), role);
    }

    public TimeSpan TempsRestant(DateTime maintenant)
    {
        return TempsRestant(maintenant, "");
    }

    // TempsRestant avana na role + umusi — Dimanche isubizwa ku wa Mbere, Samedi ni 10H00
    public TimeSpan TempsRestant(DateTime maintenant, string? role)
    {
        // Niba ifunguye ubu, igihe gisigaye ni igihe co gufunga
        if (EstOuvert(maintenant, role))
        {
            var r = (role ?? "").Trim().ToUpperInvariant();
            var fermeture = (r == "CAISSIER") ? HeureFermetureCaissier : HeureFermeture;
            var heure = TimeOnly.FromDateTime(maintenant);
            return fermeture.ToTimeSpan() - heure.ToTimeSpan();
        }

        // Niba uri imbere y'igihe co gufungura uyu musi (kandi si Dimanche)
        if (maintenant.DayOfWeek != DayOfWeek.Sunday)
        {
            var ouvertureAujourdhui = (maintenant.DayOfWeek == DayOfWeek.Saturday)
                ? HeureOuvertureSamedi
                : HeureOuverture;
            var heure = TimeOnly.FromDateTime(maintenant);
            if (heure < ouvertureAujourdhui)
                return ouvertureAujourdhui.ToTimeSpan() - heure.ToTimeSpan();
        }

        // Inyuma y'igihe co gufunga, canke Dimanche : shaka umusi ukurikira ufunguka
        var jour = maintenant.Date.AddDays(1);
        while (true)
        {
            if (jour.DayOfWeek == DayOfWeek.Sunday)
            {
                jour = jour.AddDays(1);
                continue;
            }
            var ouverture = (jour.DayOfWeek == DayOfWeek.Saturday)
                ? HeureOuvertureSamedi
                : HeureOuverture;
            return (jour + ouverture.ToTimeSpan()) - maintenant;
        }
    }
}
