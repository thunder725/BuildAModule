#pragma warning disable IDE0044
using UnityEngine;

public class WapWire : MonoBehaviour {

	[SerializeField] double[] wireLengths;
	[SerializeField] float[] wireAngles;

	[SerializeField] Material wireMaterial;
    [SerializeField] MeshRenderer selectedLight;
    [SerializeField] Material selectedLightOn, selectedLightOff;
    MeshRenderer[] wiresRenderers;

    public KMSelectable dockedWireSelectable;
	public int wireIndex;

	[HideInInspector] public BamIWiresPlugs parentWiresAndPlugs;
    [SerializeField] GameObject plugObject;

	public void HideSelf()
	{
        dockedWireSelectable.gameObject.SetActive(false);
        plugObject.SetActive(false);
        selectedLight.gameObject.SetActive(false);

    }

	public void ShowSelf()
	{
        dockedWireSelectable.gameObject.SetActive(true);
        plugObject.SetActive(true);
        selectedLight.gameObject.SetActive(true);
        wiresRenderers = new MeshRenderer[6];

        for (int i = 0; i < 6; i++)
        {
            // Create the object
            GameObject wireObject = new GameObject();
            wireObject.transform.parent = transform;
            wireObject.transform.localScale = Vector3.one;
            wireObject.transform.localPosition = Vector3.up * 0.02f;

            // Rotate it
            wireObject.transform.localEulerAngles = Vector3.up * wireAngles[i];

            // Create a dynamic mesh and give it
            wireObject.AddComponent<MeshFilter>().mesh = WirePlacement.MeshGenerator
                .GenerateWire(wireLengths[i], UnityEngine.Random.Range(i + 2, i + 5), WirePlacement.MeshGenerator.WirePiece.Uncut, false);

            // Give it a colour!
            wiresRenderers[i] = wireObject.AddComponent<MeshRenderer>();
            wiresRenderers[i].material = wireMaterial;

            // Hide it for now
            wireObject.SetActive(false);
        }

        dockedWireSelectable.OnInteract += DockedWireGetsPressed;
    }

	bool DockedWireGetsPressed()
	{
        parentWiresAndPlugs.ReceiveWireInteraction(this);
		return false;
	}

    public void HideDockedPlug()
    {
        dockedWireSelectable.gameObject.SetActive(false);
    }

    public void ShowBackDockedPlug()
    {
        dockedWireSelectable.gameObject.SetActive(true);
    }

    public void UpdateSelectedLight(bool isSelected)
    {
        selectedLight.material = isSelected ? selectedLightOn : selectedLightOff;
    }

    public void ShowWireConnection(int plugIndex)
    {
        // Hide all wires, except for the desired one
        // Values outside 0-5 hide everything
        for (int i = 0; i < 6; i ++)
        {
            wiresRenderers[i].gameObject.SetActive(i == plugIndex);
        }
    }
}
