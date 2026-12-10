
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180611370(longlong *param_1)

{
  undefined1 uVar1;
  ulonglong uVar2;
  char cVar3;
  undefined8 in_RAX;
  undefined8 uVar4;
  undefined4 extraout_var;
  longlong *plVar5;
  longlong alStack_38 [5];
  undefined2 uStack_10;
  
  _DAT_183bca8a8 = 0;
  uVar2 = rdtsc();
  _DAT_183bca8a0 =
       CONCAT44((int)((ulonglong)in_RAX >> 0x20),(int)uVar2) | uVar2 & 0xffffffff00000000;
  uVar1 = *(undefined1 *)((longlong)param_1 + 0xd32);
  *(undefined1 *)((longlong)param_1 + 0xd31) = uVar1;
  *(undefined1 *)((longlong)param_1 + 0xd32) = 0;
  *(undefined1 *)(param_1 + 0x1a9) = 0;
  (**(code **)(*param_1 + 0xf58))();
  uVar4 = (**(code **)(*param_1 + 0xbd0))(param_1);
  if ((char)uVar4 == '\0') {
    uStack_10 = 0xffff;
    alStack_38[1] = 0;
    alStack_38[2] = 0;
    alStack_38[3] = 0;
    alStack_38[4] = 0;
    FUN_1805de790(param_1,uVar1,alStack_38 + 1);
    if (*(char *)((longlong)param_1 + 0xd31) == '\0') {
      FUN_180609830(param_1,alStack_38 + 1);
    }
    FUN_180695560(param_1[0x1da],0);
    uVar4 = (**(code **)(*param_1 + 0xcb8))(param_1,alStack_38 + 1);
  }
  if (*(char *)((longlong)param_1 + 0xd31) == '\0') {
    *(undefined1 *)((longlong)param_1 + 0xd31) = 1;
  }
  _DAT_183bca8d8 = 0;
  uVar2 = rdtsc();
  _DAT_183bca8d0 = CONCAT44((int)((ulonglong)uVar4 >> 0x20),(int)uVar2) | uVar2 & 0xffffffff00000000
  ;
  DAT_183bceee0 = 0;
  (**(code **)(*param_1 + 0xb90))(param_1);
  uVar2 = rdtsc();
  _DAT_183bca8d0 = (CONCAT44(extraout_var,(int)uVar2) | uVar2 & 0xffffffff00000000) - _DAT_183bca8d0
  ;
  cVar3 = (**(code **)(*param_1 + 0xbd0))(param_1);
  if (cVar3 == '\0') {
    FUN_1806f35a0(param_1 + 0x1c1);
  }
  uVar4 = FUN_180605d60(param_1);
  if ((DAT_183bcad50 & 2) != 0) {
    plVar5 = (longlong *)(param_1[0x1da] + 0x48);
    if (param_1[0x1da] == 0) {
      plVar5 = (longlong *)0x0;
    }
    plVar5 = (longlong *)(**(code **)(*plVar5 + 0x20))(plVar5,1);
    uVar4 = (**(code **)(*plVar5 + 0x28))(plVar5,alStack_38);
    if (alStack_38[0] != 0) {
      plVar5 = (longlong *)(param_1[0x1da] + 0x48);
      if (param_1[0x1da] == 0) {
        plVar5 = (longlong *)0x0;
      }
      plVar5 = (longlong *)(**(code **)(*plVar5 + 0x20))(plVar5,1);
      uVar4 = (**(code **)(*plVar5 + 0x48))(plVar5);
      if (((int)uVar4 == 2) && (uVar4 = 0, _DAT_1836eebd0 <= (int)param_1[0x224])) {
        plVar5 = (longlong *)FUN_181ba8300(param_1);
        uVar4 = (**(code **)(*plVar5 + 0x100))(plVar5,0);
      }
    }
  }
  uVar2 = rdtsc();
  _DAT_183bca8a0 =
       (CONCAT44((int)((ulonglong)uVar4 >> 0x20),(int)uVar2) | uVar2 & 0xffffffff00000000) -
       _DAT_183bca8a0;
  return;
}

