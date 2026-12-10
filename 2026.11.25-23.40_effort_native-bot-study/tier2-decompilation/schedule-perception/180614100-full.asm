
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180614100 <.text+0x613100>:
   180614100:	40 53                	rex push rbx
   180614102:	48 83 ec 30          	sub    rsp,0x30
   180614106:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   18061410a:	48 8b d9             	mov    rbx,rcx
   18061410d:	0f 29 74 24 20       	movaps XMMWORD PTR [rsp+0x20],xmm6
   180614112:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   180614117:	0f 28 f1             	movaps xmm6,xmm1
   18061411a:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18061411d:	e8 fe a1 3f 00       	call   0x180a0e320
   180614122:	0f 28 d6             	movaps xmm2,xmm6
   180614125:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   18061412a:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   18061412f:	e8 4c df c3 ff       	call   0x180252080
   180614134:	0f 28 74 24 20       	movaps xmm6,XMMWORD PTR [rsp+0x20]
   180614139:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18061413d:	f3 0f 11 83 74 0f 00 	movss  DWORD PTR [rbx+0xf74],xmm0
   180614144:	00 
   180614145:	48 83 c4 30          	add    rsp,0x30
   180614149:	5b                   	pop    rbx
   18061414a:	c3                   	ret
