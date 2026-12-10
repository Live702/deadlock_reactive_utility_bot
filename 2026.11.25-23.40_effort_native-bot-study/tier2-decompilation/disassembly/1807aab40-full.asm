
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807aab40 <.text+0x7a9b40>:
   1807aab40:	66 45 85 c0          	test   r8w,r8w
   1807aab44:	75 67                	jne    0x1807aabad
   1807aab46:	53                   	push   rbx
   1807aab47:	48 83 ec 60          	sub    rsp,0x60
   1807aab4b:	48 8b d9             	mov    rbx,rcx
   1807aab4e:	45 33 c0             	xor    r8d,r8d
   1807aab51:	48 8d 0d d8 79 4b 03 	lea    rcx,[rip+0x34b79d8]        # 0x183c62530
   1807aab58:	ba ff ff ff ff       	mov    edx,0xffffffff
   1807aab5d:	e8 0e 92 e6 ff       	call   0x180613d70
   1807aab62:	48 8d 05 57 95 3a 02 	lea    rax,[rip+0x23a9557]        # 0x182b540c0
   1807aab69:	48 c7 44 24 28 ee 03 	mov    QWORD PTR [rsp+0x28],0x3ee
   1807aab70:	00 00 
   1807aab72:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1807aab77:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1807aab7c:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   1807aab81:	48 8d 05 78 97 3a 02 	lea    rax,[rip+0x23a9778]        # 0x182b54300
   1807aab88:	33 d2                	xor    edx,edx
   1807aab8a:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1807aab8f:	48 8b cb             	mov    rcx,rbx
   1807aab92:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   1807aab98:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   1807aab9e:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   1807aaba3:	e8 e8 b2 e6 ff       	call   0x180615e90
   1807aaba8:	48 83 c4 60          	add    rsp,0x60
   1807aabac:	5b                   	pop    rbx
   1807aabad:	c3                   	ret
