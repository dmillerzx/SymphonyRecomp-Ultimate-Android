using RecompOne.Runtime.Dispatch;

namespace Recompiled;

/// <summary>
/// Registers CD-ROM LBA aliases for Castlevania: SotN Ultimate v1.6 dynamic overlays:
/// - 45 FS_*.BIN full-screen stage binaries (identical MIPS code to base ST/* stages)
/// - 29 JPB1 Japanese banner code slots in BIN/ARC_F2.BIN (identical MIPS code -> jp_banner)
/// </summary>
public static class UltimateV16Aliases
{
    public static void Register()
    {
        // Full-Screen (FS_*.BIN) stage overlays -> base stage code overlays
        Dispatcher.RegisterLbaAlias(30405, "are"); // ST/ARE/FS_ARE.BIN
        Dispatcher.RegisterLbaAlias(30940, "cat"); // ST/CAT/FS_CAT.BIN
        Dispatcher.RegisterLbaAlias(31428, "cen"); // ST/CEN/FS_CEN.BIN
        Dispatcher.RegisterLbaAlias(32186, "dai"); // ST/DAI/FS_DAI.BIN
        Dispatcher.RegisterLbaAlias(32885, "lib"); // ST/LIB/FS_LIB.BIN
        Dispatcher.RegisterLbaAlias(33681, "no0"); // ST/NO0/FS_NO0.BIN
        Dispatcher.RegisterLbaAlias(34362, "no1"); // ST/NO1/FS_NO1.BIN
        Dispatcher.RegisterLbaAlias(34883, "no2"); // ST/NO2/FS_NO2.BIN
        Dispatcher.RegisterLbaAlias(35559, "no3"); // ST/NO3/FS_NO3.BIN
        Dispatcher.RegisterLbaAlias(36119, "no4"); // ST/NO4/FS_NO4.BIN
        Dispatcher.RegisterLbaAlias(36607, "rcat"); // ST/RCAT/FS_RCAT.BIN
        Dispatcher.RegisterLbaAlias(37297, "rdai"); // ST/RDAI/FS_RDAI.BIN
        Dispatcher.RegisterLbaAlias(37706, "rlib"); // ST/RLIB/FS_RLIB.BIN
        Dispatcher.RegisterLbaAlias(38162, "rno0"); // ST/RNO0/FS_RNO0.BIN
        Dispatcher.RegisterLbaAlias(38631, "rno1"); // ST/RNO1/FS_RNO1.BIN
        Dispatcher.RegisterLbaAlias(39080, "rno2"); // ST/RNO2/FS_RNO2.BIN
        Dispatcher.RegisterLbaAlias(39561, "rno3"); // ST/RNO3/FS_RNO3.BIN
        Dispatcher.RegisterLbaAlias(40097, "rno4"); // ST/RNO4/FS_RNO4.BIN
        Dispatcher.RegisterLbaAlias(40603, "st0"); // ST/ST0/FS_ST0.BIN
        Dispatcher.RegisterLbaAlias(41243, "np3"); // ST/NP3/FS_NP3.BIN
        Dispatcher.RegisterLbaAlias(42320, "top"); // ST/TOP/FS_TOP.BIN
        Dispatcher.RegisterLbaAlias(42722, "rcen"); // ST/RCEN/FS_RCEN.BIN
        Dispatcher.RegisterLbaAlias(43096, "rare"); // ST/RARE/FS_RARE.BIN
        Dispatcher.RegisterLbaAlias(43445, "rtop"); // ST/RTOP/FS_RTOP.BIN
        Dispatcher.RegisterLbaAlias(43780, "wrp"); // ST/WRP/FS_WRP.BIN
        Dispatcher.RegisterLbaAlias(44700, "rwrp"); // ST/RWRP/FS_RWRP.BIN
        Dispatcher.RegisterLbaAlias(45013, "dre"); // ST/DRE/FS_DRE.BIN
        Dispatcher.RegisterLbaAlias(45576, "te1"); // ST/TE1/FS_TE1.BIN
        Dispatcher.RegisterLbaAlias(46005, "te2"); // ST/TE2/FS_TE2.BIN
        Dispatcher.RegisterLbaAlias(46570, "te3"); // ST/TE3/FS_TE3.BIN
        Dispatcher.RegisterLbaAlias(47024, "te4"); // ST/TE4/FS_TE4.BIN
        Dispatcher.RegisterLbaAlias(47727, "bo0"); // BOSS/BO0/FS_BO0.BIN
        Dispatcher.RegisterLbaAlias(48169, "bo1"); // BOSS/BO1/FS_BO1.BIN
        Dispatcher.RegisterLbaAlias(48528, "bo2"); // BOSS/BO2/FS_BO2.BIN
        Dispatcher.RegisterLbaAlias(48926, "bo3"); // BOSS/BO3/FS_BO3.BIN
        Dispatcher.RegisterLbaAlias(49377, "bo4"); // BOSS/BO4/FS_BO4.BIN
        Dispatcher.RegisterLbaAlias(50163, "bo6"); // BOSS/BO6/FS_BO6.BIN
        Dispatcher.RegisterLbaAlias(50589, "rbo0"); // BOSS/RBO0/FS_RBO0.BIN
        Dispatcher.RegisterLbaAlias(50909, "mar"); // BOSS/MAR/FS_MAR.BIN
        Dispatcher.RegisterLbaAlias(51216, "rbo1"); // BOSS/RBO1/FS_RBO1.BIN
        Dispatcher.RegisterLbaAlias(52296, "rbo4"); // BOSS/RBO4/FS_RBO4.BIN
        Dispatcher.RegisterLbaAlias(52718, "rbo5"); // BOSS/RBO5/FS_RBO5.BIN
        Dispatcher.RegisterLbaAlias(53176, "rbo6"); // BOSS/RBO6/FS_RBO6.BIN
        Dispatcher.RegisterLbaAlias(53536, "rbo7"); // BOSS/RBO7/FS_RBO7.BIN
        Dispatcher.RegisterLbaAlias(53862, "rbo8"); // BOSS/RBO8/FS_RBO8.BIN

        // Japanese banner (JPB1) code slots in BIN/ARC_F2.BIN -> jp_banner
        Dispatcher.RegisterLbaAlias(59054, "jp_banner"); // stage 0
        Dispatcher.RegisterLbaAlias(59058, "jp_banner"); // stage 1
        Dispatcher.RegisterLbaAlias(59062, "jp_banner"); // stage 2
        Dispatcher.RegisterLbaAlias(59066, "jp_banner"); // stage 3
        Dispatcher.RegisterLbaAlias(59070, "jp_banner"); // stage 4
        Dispatcher.RegisterLbaAlias(59074, "jp_banner"); // stage 5
        Dispatcher.RegisterLbaAlias(59078, "jp_banner"); // stage 6
        Dispatcher.RegisterLbaAlias(59090, "jp_banner"); // stage 9
        Dispatcher.RegisterLbaAlias(59094, "jp_banner"); // stage 10
        Dispatcher.RegisterLbaAlias(59098, "jp_banner"); // stage 11
        Dispatcher.RegisterLbaAlias(59102, "jp_banner"); // stage 12
        Dispatcher.RegisterLbaAlias(59106, "jp_banner"); // stage 13
        Dispatcher.RegisterLbaAlias(59118, "jp_banner"); // stage 16
        Dispatcher.RegisterLbaAlias(59122, "jp_banner"); // stage 17
        Dispatcher.RegisterLbaAlias(59126, "jp_banner"); // stage 18
        Dispatcher.RegisterLbaAlias(59182, "jp_banner"); // stage 32
        Dispatcher.RegisterLbaAlias(59186, "jp_banner"); // stage 33
        Dispatcher.RegisterLbaAlias(59190, "jp_banner"); // stage 34
        Dispatcher.RegisterLbaAlias(59194, "jp_banner"); // stage 35
        Dispatcher.RegisterLbaAlias(59198, "jp_banner"); // stage 36
        Dispatcher.RegisterLbaAlias(59202, "jp_banner"); // stage 37
        Dispatcher.RegisterLbaAlias(59206, "jp_banner"); // stage 38
        Dispatcher.RegisterLbaAlias(59218, "jp_banner"); // stage 41
        Dispatcher.RegisterLbaAlias(59222, "jp_banner"); // stage 42
        Dispatcher.RegisterLbaAlias(59226, "jp_banner"); // stage 43
        Dispatcher.RegisterLbaAlias(59230, "jp_banner"); // stage 44
        Dispatcher.RegisterLbaAlias(59234, "jp_banner"); // stage 45
        Dispatcher.RegisterLbaAlias(59246, "jp_banner"); // stage 48
        Dispatcher.RegisterLbaAlias(59250, "jp_banner"); // stage 49
    }
}
