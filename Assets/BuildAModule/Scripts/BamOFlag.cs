#pragma warning disable IDE0044
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BamOFlag : BamOutput {

    // NOT ALL COUNTRIES WILL BE REPRESENTED!!!
    // I pick specifically countries that are in their entirety (excluding isles) in the timezone
    // so giant countries like the US are automatically excluded
    // On top of that, I just pick flags that I find pretty or interesting from a game design standpoint, don't @ me
    // And on top of that too, I had to balance flags so that the module stayed colourblind-friendly, so many "three stripes" flags have been cut
    enum Country {
        Belize, ElSalvador, // GMT -6
        Bahamas, Jamaica, Panama, // GMT -5
        AntiguaAndBarbuda, Barbados, Dominica, Grenada, // GMT -4
        Argentina, Suriname, // GMT -3
        BurkinaFaso, Iceland, Mauritania, SaoTomeAndPrincipe, // GMT +0
        Albania, Angola, CentralAfricanRepublic, EquatorialGuinea, NorthMacedonia, // GMT +1
        Burundi, Cyprus, Estonia, Eswatini, Tanzania, // GMT +2
        Belarus, Comoros, Uganda, // GMT +3
        Seychelles, // GMT +4
        Kazakhstan, Turkmenistan, // GMT +5
        Bhutan, Kyrgyzstan, // GMT +6
        Cambodia, Laos, Vietnam, // GMT +7
        Brunei, China, Philippines, Taiwan, // GMT +8
        Japan, NorthKorea, Palau, SouthKorea // GMT +9
    };
    Dictionary<int, Country[]> countriesPerDigit = new Dictionary<int, Country[]>()
    {
        { 9, new Country[]{ Country.Japan, Country.NorthKorea, Country.Palau, Country.SouthKorea } },
        { 8, new Country[]{ Country.Brunei, Country.China, Country.Philippines, Country.Taiwan } },
        { 7, new Country[]{ Country.Cambodia, Country.Laos, Country.Vietnam } },
        { 6, new Country[]{ Country.Belize,  Country.ElSalvador, Country.Bhutan, Country.Kyrgyzstan } },
        { 5, new Country[]{ Country.Bahamas, Country.Jamaica, Country.Panama, Country.Kazakhstan, Country.Turkmenistan } },
        { 4, new Country[]{ Country.AntiguaAndBarbuda, Country.Barbados, Country.Dominica, Country.Grenada, Country.Seychelles } },
        { 3, new Country[]{ Country.Argentina, Country.Suriname, Country.Belarus, Country.Comoros, Country.Uganda } },
        { 2, new Country[]{ Country.Burundi, Country.Cyprus, Country.Estonia, Country.Eswatini, Country.Tanzania } },
        { 1, new Country[]{ Country.Albania, Country.Angola, Country.CentralAfricanRepublic, Country.EquatorialGuinea, Country.NorthMacedonia } },
        { 0, new Country[]{ Country.BurkinaFaso, Country.Iceland, Country.Mauritania, Country.SaoTomeAndPrincipe } }
    };

    [SerializeField] Texture2D[] AllFlags;
    [SerializeField] Dictionary<Country, Texture2D> countryFlags;

    [SerializeField] GameObject screenObject, leftButtonObject, rightButtonObject;
    [SerializeField] KMSelectable leftButtonSelectable, rightButtonSelectable;
    [SerializeField] MeshRenderer screenMeshRenderer;
    [SerializeField] Transform progressBarCube;
    [SerializeField] AudioClip nextFlagSound, previousFlagSound;
    Material screenMeshMaterial;

    int currentlyShownFlagId;
    Country[] CountriesToShow;



    public override void HideSelf()
    {
        screenObject.SetActive(false);
        leftButtonObject.SetActive(false);
        rightButtonObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        screenObject.SetActive(true);
        leftButtonObject.SetActive(true);
        rightButtonObject.SetActive(true);

        ParseAllFlags();

        screenMeshMaterial = Instantiate<Material>(screenMeshRenderer.material);
        screenMeshRenderer.material = screenMeshMaterial;

        CountriesToShow = new Country[10];

        // Select which countries will be shown
        for (int i = 0; i < 10; i ++)
        {
            CountriesToShow[i] = countriesPerDigit[moduleScriptReference.startingDigitSequence[i]].PickRandom();
        }

        MechanismLog(true, "All 10 countries in order will be {0}", CountriesToShow.Join());

        UpdateScreenFlag(CountriesToShow[0]);


        leftButtonSelectable.OnInteract += LeftButtonPressed;
        rightButtonSelectable.OnInteract += RightButtonPressed;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[2] { leftButtonSelectable, rightButtonSelectable};
    }

    void ParseAllFlags()
    {
        countryFlags = new Dictionary<Country, Texture2D>();

        foreach (Country c in Enum.GetValues(typeof(Country)))
        {
            Texture2D relatedFlag = AllFlags.First(x => x.name == c.ToString());

            if (relatedFlag == null)
            {
                MechanismLog(true, "Couldn't find a Flag for country '{0}'", c.ToString());
                return;
            }
            countryFlags.Add(c, relatedFlag);
        }
    }


    bool LeftButtonPressed()
    {
        // Visual and Sound feedback
        leftButtonSelectable.AddInteractionPunch(0.7f);
        moduleScriptReference.audioManager.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);

        StartButtonInteractionFeedback(leftButtonSelectable.transform, Axis.Y, -0.003f, 0, .15f);

        if (currentlyShownFlagId != 0)
        {
            PlaySoundAndForget(previousFlagSound);

            currentlyShownFlagId--;
            UpdateScreenFlag(CountriesToShow[currentlyShownFlagId]);
        }

        return false;
    }

    bool RightButtonPressed()
    {
        // Visual and Sound feedback
        rightButtonSelectable.AddInteractionPunch(0.7f);
        moduleScriptReference.audioManager.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);

        StartButtonInteractionFeedback(rightButtonSelectable.transform, Axis.Y, -0.003f, 0, .15f);

        if (currentlyShownFlagId != 9)
        {
            PlaySoundAndForget(nextFlagSound);

            currentlyShownFlagId++;
            UpdateScreenFlag(CountriesToShow[currentlyShownFlagId]);
        }

        return false;
    }

    void UpdateScreenFlag(Country flag)
    {
        screenMeshMaterial.SetTexture("_MainTex", countryFlags[flag]);
        progressBarCube.localPosition = new Vector3(Mathf.Lerp(-0.4f, 0.4f, (float)currentlyShownFlagId/9), 0.41f, -0.415f);
    }
}
