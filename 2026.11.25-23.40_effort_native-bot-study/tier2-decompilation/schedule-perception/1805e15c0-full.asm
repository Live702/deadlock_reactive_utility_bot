
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e15c0 <.text+0x5e05c0>:
   1805e15c0:	48 83 ec 68          	sub    rsp,0x68
   1805e15c4:	8b 15 92 96 5e 03    	mov    edx,DWORD PTR [rip+0x35e9692]        # 0x183bcac5c
   1805e15ca:	48 8d 05 ff 2c 52 02 	lea    rax,[rip+0x2522cff]        # 0x182b042d0
   1805e15d1:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1805e15d6:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1805e15db:	48 8d 05 c6 2d 52 02 	lea    rax,[rip+0x2522dc6]        # 0x182b043a8
   1805e15e2:	48 c7 44 24 28 0f 06 	mov    QWORD PTR [rsp+0x28],0x60f
   1805e15e9:	00 00 
   1805e15eb:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   1805e15f0:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1805e15f5:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   1805e15fb:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1805e15fe:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   1805e1603:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   1805e1609:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1805e160f:	b0 01                	mov    al,0x1
   1805e1611:	48 83 c4 68          	add    rsp,0x68
   1805e1615:	c3                   	ret
