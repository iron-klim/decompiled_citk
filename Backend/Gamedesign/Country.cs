using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign;

public class Country
{
  [JsonProperty]
  public bool activeInGame;
  [JsonProperty]
  public Country.EconomyAllianceType economyAlliance = Country.EconomyAllianceType.None;
  [JsonProperty]
  public Country.MilitaryAllianceType militaryAlliance = Country.MilitaryAllianceType.None;
  [JsonProperty]
  public Country.LeaderType leaderType = Country.LeaderType.None;
  [JsonProperty]
  public Country.LeaderType? lastLeader;
  [JsonProperty]
  public Country.LeaderType? previousLeader;
  [JsonProperty]
  public DateTime? leaderChangeDate;
  [JsonProperty]
  public Country.GovernmentType? governmentType;
  [JsonProperty]
  public Country.ZoneType zoneType;
  [JsonProperty]
  public Country.PartyName rulingPartyName = Country.PartyName.None;
  [JsonProperty]
  public Country.PuppetType puppetType = Country.PuppetType.None;
  [JsonProperty]
  public Country.BasesType hasBase = Country.BasesType.None;
  [JsonProperty]
  public Countries? puppetOf;
  [JsonProperty]
  private float relationshipWithPlayer;
  [JsonProperty]
  public bool needRelations;
  [JsonProperty]
  public bool specialName;
  [JsonProperty]
  public bool isCoupAvailable;
  [JsonProperty]
  public bool trade;
  [JsonProperty]
  private int tradeValue = 1;
  [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
  public List<int> additionalValues = new List<int>();
  [JsonProperty]
  public bool underOurSanctions;
  [JsonProperty]
  public int stateOfEmergency;
  [JsonProperty]
  public int treasonTimer;
  [JsonProperty]
  private float foreignPolicyVector;
  [JsonProperty]
  private float socPolStability;
  [JsonProperty]
  private float economicStability;
  [JsonProperty]
  private float liberalizationVector;
  [JsonProperty]
  public bool hasNuclearWeapon;
  [JsonProperty]
  public bool nuclearPower;
  [JsonProperty]
  public bool isNuclearWeaponActive;
  [JsonProperty]
  public Dictionary<Countries, float> pointOfInfluence = new Dictionary<Countries, float>()
  {
    {
      Countries.USA,
      0.0f
    },
    {
      Countries.France,
      0.0f
    },
    {
      Countries.USSR,
      0.0f
    },
    {
      Countries.China,
      0.0f
    },
    {
      Countries.Britain,
      0.0f
    }
  };

  [JsonIgnore]
  public int TradeValue
  {
    get => this.tradeValue * 3;
    set => this.tradeValue = value;
  }

  [JsonIgnore]
  public float RelationshipWithPlayer
  {
    get => this.relationshipWithPlayer;
    set => this.relationshipWithPlayer = Mathf.Clamp(value, 0.0f, 100f);
  }

  [JsonIgnore]
  public float Stability
  {
    get => (float) (((double) this.SocPolStability + (double) this.EconomicStability) * 0.5);
  }

  [JsonIgnore]
  public float ForeignPolicyVector
  {
    get => this.foreignPolicyVector;
    set => this.foreignPolicyVector = Mathf.Clamp(value, 0.0f, 100f);
  }

  [JsonIgnore]
  public float LiberalizationVector
  {
    get => this.liberalizationVector;
    set => this.liberalizationVector = Mathf.Clamp(value, 0.0f, 100f);
  }

  [JsonIgnore]
  public float SocPolStability
  {
    get => this.socPolStability;
    set => this.socPolStability = Mathf.Clamp(value, 0.0f, 100f);
  }

  [JsonIgnore]
  public float EconomicStability
  {
    get => this.economicStability;
    set => this.economicStability = Mathf.Clamp(value, 0.0f, 100f);
  }

  public enum MilitaryAllianceType
  {
    NATO,
    PartnershipNATO,
    WarsawPact,
    OfficialNeutrality,
    AACS,
    None,
  }

  public enum LeaderType
  {
    Loyal,
    Moderate,
    Separatist,
    None,
  }

  public enum EconomyAllianceType
  {
    EU,
    COMECON,
    AssociativeCOMECON,
    WAFT,
    Trade,
    TiesDisruption,
    None,
  }

  public enum ZoneType
  {
    Space,
    WestEurope,
    EastEurope,
    SovietZone,
    SouthEastAsia,
    MiddleEast,
    OtherAsia,
    Africa,
    NorthAmerica,
    SouthAmerica,
    Oceania,
  }

  public enum GovernmentType
  {
    ConstructingCommunism,
    ConservativeSocialism,
    SocialistReformism,
    SocialismNationalSpecific,
    LeftNationalism,
    LeftPragmatism,
    DemocraticSocialism,
    SocialDemocracy,
    Centrism,
    LiberalProgressive,
    LiberalConservative,
    PopulistConservative,
    RightPopulism,
    MarketAuthoritarian,
    ReactonaryAuthoritarian,
    ClassicalLiberalism,
    LiberalCorporativism,
  }

  public enum PuppetType
  {
    Autonomy,
    InnerState,
    EqualState,
    PuppetOtherState,
    Occupied,
    UnderInfluence,
    None,
  }

  public enum PartyName
  {
    CommunistParty,
    SocialistParty,
    LeftNationalismParty,
    LeftPragmatismParty,
    SocialDemocracyParty,
    CentristParty,
    LiberalConservativeParty,
    LiberalProgressiveParty,
    PopulistConservativeParty,
    RightPopulismParty,
    MarketAuthoritarianParty,
    ReactonaryAuthoritarianParty,
    ClassicalLiberalismParty,
    LiberalCorporativismParty,
    None,
  }

  public enum BasesType
  {
    American,
    Soviet,
    None,
  }
}
