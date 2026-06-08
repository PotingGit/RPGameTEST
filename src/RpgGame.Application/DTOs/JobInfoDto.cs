namespace RpgGame.Application.DTOs;

public record JobInfoDto(
    string Name,
    int BaseAtk,
    int Range,
    int CritRate,
    string Description
);
