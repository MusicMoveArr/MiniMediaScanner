namespace MiniMediaScanner.Models.Tidal;

public class TidalSearchDataListResponse
{
    public List<TidalSearchDataEntity> Data { get; set; }
    
    public List<TidalSearchDataEntity> Included { get; set; }
}