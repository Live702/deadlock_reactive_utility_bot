
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180615e90 <.text+0x614e90>:
   180615e90:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   180615e95:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   180615e9a:	57                   	push   rdi
   180615e9b:	48 83 ec 20          	sub    rsp,0x20
   180615e9f:	0f b6 da             	movzx  ebx,dl
   180615ea2:	48 8b f9             	mov    rdi,rcx
   180615ea5:	48 81 c1 08 0e 00 00 	add    rcx,0xe08
   180615eac:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   180615eb1:	49 8b f0             	mov    rsi,r8
   180615eb4:	e8 f7 6f 0d 00       	call   0x1806eceb0
   180615eb9:	84 db                	test   bl,bl
   180615ebb:	75 12                	jne    0x180615ecf
   180615ebd:	8b 15 d1 4d 5b 03    	mov    edx,DWORD PTR [rip+0x35b4dd1]        # 0x183bcac94
   180615ec3:	48 8b cf             	mov    rcx,rdi
   180615ec6:	e8 b5 e5 fd ff       	call   0x1805f4480
   180615ecb:	84 c0                	test   al,al
   180615ecd:	75 21                	jne    0x180615ef0
   180615ecf:	0f 10 06             	movups xmm0,XMMWORD PTR [rsi]
   180615ed2:	c7 87 54 0e 00 00 03 	mov    DWORD PTR [rdi+0xe54],0x3
   180615ed9:	00 00 00 
   180615edc:	f2 0f 10 4e 10       	movsd  xmm1,QWORD PTR [rsi+0x10]
   180615ee1:	0f 11 87 a0 0e 00 00 	movups XMMWORD PTR [rdi+0xea0],xmm0
   180615ee8:	f2 0f 11 8f b0 0e 00 	movsd  QWORD PTR [rdi+0xeb0],xmm1
   180615eef:	00 
   180615ef0:	48 8b 5c 24 38       	mov    rbx,QWORD PTR [rsp+0x38]
   180615ef5:	48 8b 74 24 40       	mov    rsi,QWORD PTR [rsp+0x40]
   180615efa:	48 83 c4 20          	add    rsp,0x20
   180615efe:	5f                   	pop    rdi
   180615eff:	c3                   	ret
