using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;
using RpgGame.Domain.Job;

namespace RpgGame.Application.Services;

public class JobService(IPlayerRepository repo)
{
    private static readonly string[] AvailableJobs = ["戰士", "弓箭手", "盜賊", "教官"];

    public IReadOnlyList<JobInfoDto> GetAvailableJobs()
        => AvailableJobs
            .Select(name => JobRegistry.Get(name))
            .Select(j => new JobInfoDto(
                Name: j.Name,
                BaseAtk: j.BaseAtk,
                Range: j.Attack.Range,
                CritRate: j.CritRate,
                Description: BuildDescription(j)
            ))
            .ToList();

    public async Task<bool> ChangeJobAsync(Guid playerId, string jobName)
    {
        if (!AvailableJobs.Contains(jobName)) return false;

        var player = await repo.GetByIdAsync(playerId);
        if (player == null || !player.CanChangeJob) return false;

        var currentJob = JobRegistry.Get(player.JobName);
        var newJob = JobRegistry.Get(jobName);
        int atkDelta = newJob.BaseAtk - currentJob.BaseAtk;
        int rangeDelta = newJob.Attack.Range - currentJob.Attack.Range;

        player.ChangeJob(jobName, atkDelta, rangeDelta);
        await repo.SaveAsync(player);
        return true;
    }

    private static string BuildDescription(JobConfig j) => j.Name switch
    {
        "戰士"   => "高攻近戰，爆擊率最高",
        "弓箭手" => "遠程攻擊，射程 3 格",
        "盜賊"   => "快速移動，靈活近戰",
        "教官"   => "均衡型，射程 2 格高爆擊",
        _        => ""
    };
}
