
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fa50 <.text+0x82ea50>:
   18082fa50:	40 55                	rex push rbp
   18082fa52:	41 56                	push   r14
   18082fa54:	48 8d 6c 24 e8       	lea    rbp,[rsp-0x18]
   18082fa59:	48 81 ec 18 01 00 00 	sub    rsp,0x118
   18082fa60:	48 8b 05 29 2e 43 03 	mov    rax,QWORD PTR [rip+0x3432e29]        # 0x183c62890
   18082fa67:	4c 8b f1             	mov    r14,rcx
   18082fa6a:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18082fa6e:	0f 85 82 06 00 00    	jne    0x1808300f6
   18082fa74:	e8 17 d1 5e 00       	call   0x180e1cb90
   18082fa79:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18082fa7d:	41 0f 2e 86 84 17 00 	ucomiss xmm0,DWORD PTR [r14+0x1784]
   18082fa84:	00 
   18082fa85:	7a 24                	jp     0x18082faab
   18082fa87:	75 22                	jne    0x18082faab
   18082fa89:	f3 0f 10 40 04       	movss  xmm0,DWORD PTR [rax+0x4]
   18082fa8e:	41 0f 2e 86 88 17 00 	ucomiss xmm0,DWORD PTR [r14+0x1788]
   18082fa95:	00 
   18082fa96:	7a 13                	jp     0x18082faab
   18082fa98:	75 11                	jne    0x18082faab
   18082fa9a:	f3 0f 10 40 08       	movss  xmm0,DWORD PTR [rax+0x8]
   18082fa9f:	41 0f 2e 86 8c 17 00 	ucomiss xmm0,DWORD PTR [r14+0x178c]
   18082faa6:	00 
   18082faa7:	7a 02                	jp     0x18082faab
   18082faa9:	74 27                	je     0x18082fad2
   18082faab:	49 8b ce             	mov    rcx,r14
   18082faae:	e8 dd d0 5e 00       	call   0x180e1cb90
   18082fab3:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   18082fab7:	f2 41 0f 11 86 84 17 	movsd  QWORD PTR [r14+0x1784],xmm0
   18082fabe:	00 00 
   18082fac0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   18082fac3:	41 89 86 8c 17 00 00 	mov    DWORD PTR [r14+0x178c],eax
   18082faca:	41 c6 86 50 0d 00 00 	mov    BYTE PTR [r14+0xd50],0x1
   18082fad1:	01 
   18082fad2:	48 b8 00 00 00 00 00 	movabs rax,0x100000000000
   18082fad9:	10 00 00 
   18082fadc:	49 85 86 30 17 00 00 	test   QWORD PTR [r14+0x1730],rax
   18082fae3:	0f 85 0d 06 00 00    	jne    0x1808300f6
   18082fae9:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   18082faf0:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082faf3:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   18082faf9:	84 c0                	test   al,al
   18082fafb:	0f 84 f5 05 00 00    	je     0x1808300f6
   18082fb01:	49 8b ce             	mov    rcx,r14
   18082fb04:	e8 07 a7 fe ff       	call   0x18081a210
   18082fb09:	84 c0                	test   al,al
   18082fb0b:	0f 84 e5 05 00 00    	je     0x1808300f6
