using TMPro;
using UnityEngine;

public class CollectRessourses : MonoBehaviour
{
    public int Cardboard = 0;
    public int FoodContainer = 0;
    public int Glass = 0;
    public int HazardousWaste = 0;
    public int Metal = 0;
    public int MiscellaneousTrash = 0;
    public int OrganicsWaste = 0;
    public int Paper = 0;
    public int Plastic = 0;
    public int Textile = 0;
   
    
    [SerializeField] private TMP_Text CardboardText;
    [SerializeField] private TMP_Text FoodContainerText;
    [SerializeField] private TMP_Text GlassText;
    [SerializeField] private TMP_Text HazardousWasteText;
    [SerializeField] private TMP_Text MetalText;
    [SerializeField] private TMP_Text MiscellaneousTrashText;
    [SerializeField] private TMP_Text OrganicsWasteText;
    [SerializeField] private TMP_Text PaperText;
    [SerializeField] private TMP_Text PlasticText;
    [SerializeField] private TMP_Text TextileText;

    public void CardboardRes()
    {

        Cardboard++;
        Debug.Log(Cardboard); //////////////
        CardboardText.text = Cardboard.ToString();
    }


    public void FoodContainerRes()
    {

        FoodContainer++;
        Debug.Log(FoodContainer); //////////////
        FoodContainerText.text = FoodContainer.ToString();

    }

    public void GlassRes()
    {

        Glass++;
        Debug.Log(Glass); //////////////
        GlassText.text = Glass.ToString();

    }
    public void HazardousWasteRes()
    {

        HazardousWaste++;
        Debug.Log(HazardousWaste); //////////////
        HazardousWasteText.text = HazardousWaste.ToString();

    }

    public void MetalRes()
    {

        Metal++;
        Debug.Log(Metal); //////////////
        MetalText.text = Metal.ToString();

    }

    public void MiscellaneousTrashRes()
    {

        MiscellaneousTrash++;
        Debug.Log(MiscellaneousTrash); //////////////
        MiscellaneousTrashText.text = MiscellaneousTrash.ToString();

    }

    public void OrganicsWasteRes()
    {

        OrganicsWaste++;
        Debug.Log(OrganicsWaste); //////////////
        OrganicsWasteText.text = OrganicsWaste.ToString();

    }

    public void PaperRes()
    {

        Paper++;
        Debug.Log(Paper); //////////////
        PaperText.text = Paper.ToString();

    }

    public void PlasticRes()
    {

        Plastic++;
        Debug.Log(Plastic); //////////////
        PlasticText.text = Plastic.ToString();

    }

    public void TextileRes()
    {

        Textile++;
        Debug.Log(Textile); //////////////
        TextileText.text = Textile.ToString();

    }





    /// <summary>
    /// // minus below
    /// </summary>

    public void minusCardboardRes()
    {

        Cardboard--;
        Debug.Log(Cardboard); //////////////
        CardboardText.text = Cardboard.ToString();
    }


    public void minusFoodContainerRes()
    {

        FoodContainer--;
        Debug.Log(FoodContainer); //////////////
        FoodContainerText.text = FoodContainer.ToString();

    }

    public void minusGlassRes()
    {

        Glass--;
        Debug.Log(Glass); //////////////
        GlassText.text = Glass.ToString();

    }
    public void minusHazardousWasteRes()
    {

        HazardousWaste--;
        Debug.Log(HazardousWaste); //////////////
        HazardousWasteText.text = HazardousWaste.ToString();

    }

    public void minusMetalRes()
    {

        Metal--;
        Debug.Log(Metal); //////////////
        MetalText.text = Metal.ToString();

    }

    public void minusMiscellaneousTrashRes()
    {

        MiscellaneousTrash--;
        Debug.Log(MiscellaneousTrash); //////////////
        MiscellaneousTrashText.text = MiscellaneousTrash.ToString();

    }

    public void minusOrganicsWasteRes()
    {

        OrganicsWaste--;
        Debug.Log(OrganicsWaste); //////////////
        OrganicsWasteText.text = OrganicsWaste.ToString();

    }

    public void minusPaperRes()
    {

        Paper--;
        Debug.Log(Paper); //////////////
        PaperText.text = Paper.ToString();

    }

    public void minusPlasticRes()
    {

        Plastic--;
        Debug.Log(Plastic); //////////////
        PlasticText.text = Plastic.ToString();

    }

    public void minusTextileRes()
    {

        Textile--;
        Debug.Log(Textile); //////////////
        TextileText.text = Textile.ToString();

    }

}
