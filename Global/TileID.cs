// Terraria 1.1 IDs only. IDs above 149 belong to modded tiles here.

// Tile IDs
const int TileDirt = 0;
const int TileGrass = 2;
const int TileWeeds = 3;
const int TileTorch = 4;
const int TileTree = 5;
const int TileClosedDoor = 10;
const int TileOpenDoor = 11;
const int TileLifeCrystal = 12;
const int TileBottle = 13;
const int TileSapling = 20;
const int TileChest = 21;
const int TileCorruptGrass = 23;
const int TileSmallCorruptPlant = 24;
const int TileEbonstone = 25;
const int TileDemonAltar = 26;
const int TilePiggyBank = 29;
const int TileCorruptionBarb = 32;
const int TileCandle = 33;
const int TileWaterCandle = 49;
const int TileBooks = 50;
const int TileSand = 53;
const int TileSign = 55;
const int TileAsh = 57;
const int TileMud = 59;
const int TileJungleGrass = 60;
const int TileSmallJunglePlant = 61;
const int TileJungleVine = 62;
const int TileThorns = 69;
const int TileMushroomGrass = 70;
const int TileGlowingMushroom = 71;
const int TileMushroomStalk = 72;
const int TileSmallPlant = 73;
const int TileSmallPlant2 = 74;
const int TileHellforge = 77;
const int TileClayPot = 78;
const int TileBed = 79;
const int TileCactus = 80;
const int TileCoral = 81;
const int TileHerbSprout = 82;
const int TileHerbGrown = 83;
const int TileHerbBloomed = 84;
const int TileTombstone = 85;
const int TileDrawer = 88;
const int TileSafe = 97;
const int TileGrandfatherClock = 104;
const int TileHallowedGrass = 109;
const int TileHallowedPlant = 110;
const int TileEbonsand = 112;
const int TileHallowedFlower = 113;
const int TilePearlsand = 116;
const int TileWoodenBeam = 124;
const int TileCrystalBall = 125;
const int TileLever = 132;
const int TileSwitch = 136;
const int TileBoulder = 138;
const int TileMusicBox = 139;
const int TileTimer = 144;
const int TileSnow = 147;

// Item IDs
const int ItemAcorn = 27;
const int ItemCorruptSeeds = 59;
const int ItemGrassSeeds = 62;
const int ItemMushroomGrassSeeds = 194;
const int ItemJungleGrassSeeds = 195;
const int ItemEmptyBucket = 205;
const int ItemStaffOfRegrowth = 213;
const int ItemHallowedSeeds = 369;
const int ItemWrench = 509;
const int ItemWireCutter = 510;
const int ItemCursedTorch = 523;

// Herb styles (placeStyle of the seed)
const int HerbDaybloom = 0;
const int HerbMoonglow = 1;
const int HerbBlinkroot = 2;
const int HerbDeathweed = 3;
const int HerbWaterleaf = 4;
const int HerbFireblossom = 5;

// Other limits
const int WorldMargin = 10;  // tiles kept clear of the world edge
const int TorchSpacing = 8;  // no new torch within this many tiles of one
const int MinBucketLiquid = 100;  // liquid needed around a tile to scoop it
const double FireblossomTime = 40500.0;  // evening time from which it blooms

// Any solid tile with a standable top, so modded platforms count too
public static bool IsPlatform(int type)
{
    return Main.tileSolid[type] && Main.tileSolidTop[type];
}

static readonly HashSet<int> BreakableWhenPlacing = new HashSet<int>
{
    TileCoral
};

static readonly HashSet<int> Boulders = new HashSet<int>
{
    TileBoulder
};

static readonly HashSet<int> CommonSapling = new HashSet<int>
{
    TileSapling
};

static readonly HashSet<int> NotReallySolid = new HashSet<int>
{
    TileClosedDoor,
    TileOpenDoor
};

static readonly HashSet<int> IsBeam = new HashSet<int>
{
    TileWoodenBeam
};

static readonly HashSet<int> IsATreeTrunk = new HashSet<int>
{
    TileTree,
    TileMushroomStalk
};

static readonly HashSet<int> BasicDresser = new HashSet<int>
{
    TileDrawer
};

static readonly HashSet<int> BasicChest = new HashSet<int>
{
    TileChest
};

static readonly HashSet<int> BasicChestFake = new HashSet<int>();  // none in 1.1

static readonly HashSet<int> StorageTiles = new HashSet<int>
{
    TileChest,
    TilePiggyBank,
    TileSafe
};

// Plants that do not get in the way of a new tree
static readonly HashSet<int> SmallPlants = new HashSet<int>
{
    TileWeeds,
    TileSmallCorruptPlant,
    TileCorruptionBarb,
    TileSmallJunglePlant,
    TileJungleVine,
    TileThorns,
    TileGlowingMushroom,
    TileSmallPlant,
    TileSmallPlant2,
    TileHerbSprout,
    TileHerbGrown,
    TileHerbBloomed,
    TileHallowedPlant,
    TileHallowedFlower
};

// Soil an acorn can be planted on (jungle grass is handled separately)
static readonly HashSet<int> AcornSoils = new HashSet<int>
{
    TileGrass,
    TileCorruptGrass,
    TileSand,
    TileHallowedGrass,
    TileEbonsand,
    TilePearlsand,
    TileSnow
};

// With the mouse on one of these, the smart cursor stays out of the way
static readonly HashSet<int> InteractibleTiles = new HashSet<int>
{
    TileTorch,
    TileClosedDoor,
    TileOpenDoor,
    TileBottle,
    TileChest,
    TilePiggyBank,
    TileCandle,
    TileWaterCandle,
    TileBooks,
    TileSign,
    TileBed,
    TileTombstone,
    TileDrawer,
    TileSafe,
    TileGrandfatherClock,
    TileCrystalBall,
    TileLever,
    TileSwitch,
    TileMusicBox,
    TileTimer
};

// Tiles the smart cursor outlines: doors and storage
public static bool IsOutlined(int type)
{
    return type == TileClosedDoor || type == TileOpenDoor || StorageTiles.Contains(type);
}

public static readonly Dictionary<int, int> SmartCursorPickaxePriorityOverride =
    new Dictionary<int, int>
{
    { TileLifeCrystal, 1 }
};

public static int GetPickaxePriorityOverride(int tileType)
{
    int value;
    if (SmartCursorPickaxePriorityOverride.TryGetValue(tileType, out value))
        return value;

    return 0;
}

// Item IDs, not tile IDs
static readonly HashSet<int> GrassSeeds = new HashSet<int>
{
    ItemCorruptSeeds,
    ItemGrassSeeds,
    ItemMushroomGrassSeeds,
    ItemJungleGrassSeeds,
    ItemHallowedSeeds
};
