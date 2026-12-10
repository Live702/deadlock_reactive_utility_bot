
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e1a50 <.text+0x7e0a50>:
   1807e1a50:	40 53                	rex push rbx
   1807e1a52:	48 83 ec 30          	sub    rsp,0x30
   1807e1a56:	48 8b 05 43 0e 48 03 	mov    rax,QWORD PTR [rip+0x3480e43]        # 0x183c628a0
   1807e1a5d:	48 8b da             	mov    rbx,rdx
   1807e1a60:	f2 41 0f 10 00       	movsd  xmm0,QWORD PTR [r8]
   1807e1a65:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1807e1a69:	41 8b 40 08          	mov    eax,DWORD PTR [r8+0x8]
   1807e1a6d:	74 10                	je     0x1807e1a7f
   1807e1a6f:	f2 0f 11 02          	movsd  QWORD PTR [rdx],xmm0
   1807e1a73:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
   1807e1a76:	48 8b c2             	mov    rax,rdx
   1807e1a79:	48 83 c4 30          	add    rsp,0x30
   1807e1a7d:	5b                   	pop    rbx
   1807e1a7e:	c3                   	ret
   1807e1a7f:	4c 8d 44 24 20       	lea    r8,[rsp+0x20]
   1807e1a84:	f2 0f 11 44 24 20    	movsd  QWORD PTR [rsp+0x20],xmm0
   1807e1a8a:	89 44 24 28          	mov    DWORD PTR [rsp+0x28],eax
   1807e1a8e:	e8 cd ab 54 00       	call   0x180d2c660
   1807e1a93:	48 8b c3             	mov    rax,rbx
   1807e1a96:	48 83 c4 30          	add    rsp,0x30
   1807e1a9a:	5b                   	pop    rbx
   1807e1a9b:	c3                   	ret
