
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180868b10 <.text+0x867b10>:
   180868b10:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180868b15:	57                   	push   rdi
   180868b16:	48 83 ec 40          	sub    rsp,0x40
   180868b1a:	48 8b f9             	mov    rdi,rcx
   180868b1d:	e8 de d4 d8 ff       	call   0x1805f6000
   180868b22:	48 85 c0             	test   rax,rax
   180868b25:	0f 84 55 01 00 00    	je     0x180868c80
   180868b2b:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   180868b2f:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180868b34:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180868b37:	e8 74 53 1b 00       	call   0x180a1deb0
   180868b3c:	48 8d 97 80 18 00 00 	lea    rdx,[rdi+0x1880]
   180868b43:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180868b48:	e8 43 d0 9e ff       	call   0x180255b90
   180868b4d:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180868b54:	f3 0f 10 88 b4 0c 00 	movss  xmm1,DWORD PTR [rax+0xcb4]
   180868b5b:	00 
   180868b5c:	0f 2f c8             	comiss xmm1,xmm0
   180868b5f:	0f 87 0e 01 00 00    	ja     0x180868c73
   180868b65:	48 8b 9f 68 18 00 00 	mov    rbx,QWORD PTR [rdi+0x1868]
   180868b6c:	48 81 c3 e0 10 00 00 	add    rbx,0x10e0
   180868b73:	74 21                	je     0x180868b96
   180868b75:	48 8b cb             	mov    rcx,rbx
   180868b78:	e8 63 47 cf ff       	call   0x18055d2e0
   180868b7d:	84 c0                	test   al,al
   180868b7f:	0f 85 ee 00 00 00    	jne    0x180868c73
   180868b85:	48 8b cb             	mov    rcx,rbx
   180868b88:	e8 63 2c ce ff       	call   0x18054b7f0
   180868b8d:	48 85 c0             	test   rax,rax
   180868b90:	0f 85 dd 00 00 00    	jne    0x180868c73
   180868b96:	48 8b cf             	mov    rcx,rdi
   180868b99:	0f 29 74 24 30       	movaps XMMWORD PTR [rsp+0x30],xmm6
   180868b9e:	e8 5d d4 d8 ff       	call   0x1805f6000
   180868ba3:	48 8b c8             	mov    rcx,rax
   180868ba6:	e8 e5 08 5d 00       	call   0x180e39490
   180868bab:	48 8b cf             	mov    rcx,rdi
   180868bae:	48 8b d8             	mov    rbx,rax
   180868bb1:	e8 da 08 5d 00       	call   0x180e39490
   180868bb6:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   180868bba:	f3 0f 10 53 04       	movss  xmm2,DWORD PTR [rbx+0x4]
   180868bbf:	f2 0f 10 18          	movsd  xmm3,QWORD PTR [rax]
   180868bc3:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
   180868bc6:	f3 0f 5c c3          	subss  xmm0,xmm3
   180868bca:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180868bd1:	0f 28 cb             	movaps xmm1,xmm3
   180868bd4:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   180868bd8:	f3 0f 5c d1          	subss  xmm2,xmm1
   180868bdc:	89 4c 24 28          	mov    DWORD PTR [rsp+0x28],ecx
   180868be0:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180868be5:	f2 0f 11 5c 24 20    	movsd  QWORD PTR [rsp+0x20],xmm3
   180868beb:	f3 0f 10 b0 6c 0c 00 	movss  xmm6,DWORD PTR [rax+0xc6c]
   180868bf2:	00 
   180868bf3:	f3 0f 11 44 24 58    	movss  DWORD PTR [rsp+0x58],xmm0
   180868bf9:	f3 0f 11 54 24 5c    	movss  DWORD PTR [rsp+0x5c],xmm2
   180868bff:	e8 ac 34 a3 ff       	call   0x18029c0b0
   180868c04:	f3 0f 59 f6          	mulss  xmm6,xmm6
   180868c08:	0f 2f c6             	comiss xmm0,xmm6
   180868c0b:	0f 28 74 24 30       	movaps xmm6,XMMWORD PTR [rsp+0x30]
   180868c10:	77 6e                	ja     0x180868c80
   180868c12:	48 8b cf             	mov    rcx,rdi
   180868c15:	e8 e6 d3 d8 ff       	call   0x1805f6000
   180868c1a:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180868c21:	48 8b d8             	mov    rbx,rax
   180868c24:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   180868c27:	4c 8b 82 c8 05 00 00 	mov    r8,QWORD PTR [rdx+0x5c8]
   180868c2e:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180868c33:	41 ff d0             	call   r8
   180868c36:	41 b0 01             	mov    r8b,0x1
   180868c39:	48 8b d3             	mov    rdx,rbx
   180868c3c:	48 8b c8             	mov    rcx,rax
   180868c3f:	e8 5c 58 3f 00       	call   0x180c5e4a0
   180868c44:	84 c0                	test   al,al
   180868c46:	74 38                	je     0x180868c80
   180868c48:	48 8d 8f 08 0e 00 00 	lea    rcx,[rdi+0xe08]
   180868c4f:	45 33 c0             	xor    r8d,r8d
   180868c52:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180868c57:	e8 14 a4 e8 ff       	call   0x1806f3070
   180868c5c:	48 8b 44 24 60       	mov    rax,QWORD PTR [rsp+0x60]
   180868c61:	48 3b 05 50 17 43 03 	cmp    rax,QWORD PTR [rip+0x3431750]        # 0x183c9a3b8
   180868c68:	74 16                	je     0x180868c80
   180868c6a:	48 3b 05 4f 17 43 03 	cmp    rax,QWORD PTR [rip+0x343174f]        # 0x183c9a3c0
   180868c71:	74 0d                	je     0x180868c80
   180868c73:	b0 01                	mov    al,0x1
   180868c75:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   180868c7a:	48 83 c4 40          	add    rsp,0x40
   180868c7e:	5f                   	pop    rdi
   180868c7f:	c3                   	ret
   180868c80:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   180868c85:	32 c0                	xor    al,al
   180868c87:	48 83 c4 40          	add    rsp,0x40
   180868c8b:	5f                   	pop    rdi
   180868c8c:	c3                   	ret
