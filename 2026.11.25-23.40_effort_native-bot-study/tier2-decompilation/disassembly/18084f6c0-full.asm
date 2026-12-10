
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084f6c0 <.text+0x84e6c0>:
   18084f6c0:	40 53                	rex push rbx
   18084f6c2:	48 83 ec 20          	sub    rsp,0x20
   18084f6c6:	48 8b d9             	mov    rbx,rcx
   18084f6c9:	e8 92 80 dc ff       	call   0x180617760
   18084f6ce:	48 8b 05 63 2e 41 03 	mov    rax,QWORD PTR [rip+0x3412e63]        # 0x183c62538
   18084f6d5:	83 78 58 00          	cmp    DWORD PTR [rax+0x58],0x0
   18084f6d9:	7e 29                	jle    0x18084f704
   18084f6db:	48 8d 8b 08 0e 00 00 	lea    rcx,[rbx+0xe08]
   18084f6e2:	45 33 c0             	xor    r8d,r8d
   18084f6e5:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   18084f6ea:	e8 51 d7 e9 ff       	call   0x1806ece40
   18084f6ef:	48 8b 05 7a 32 41 03 	mov    rax,QWORD PTR [rip+0x341327a]        # 0x183c62970
   18084f6f6:	48 39 44 24 38       	cmp    QWORD PTR [rsp+0x38],rax
   18084f6fb:	74 07                	je     0x18084f704
   18084f6fd:	c6 83 98 18 00 00 01 	mov    BYTE PTR [rbx+0x1898],0x1
   18084f704:	48 83 c4 20          	add    rsp,0x20
   18084f708:	5b                   	pop    rbx
   18084f709:	c3                   	ret
