
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d43aa0 <.text+0xd42aa0>:
   180d43aa0:	40 53                	rex push rbx
   180d43aa2:	55                   	push   rbp
   180d43aa3:	56                   	push   rsi
   180d43aa4:	48 81 ec c0 00 00 00 	sub    rsp,0xc0
   180d43aab:	48 8d 05 8e 11 ee 01 	lea    rax,[rip+0x1ee118e]        # 0x182c24c40
   180d43ab2:	48 c7 44 24 28 11 03 	mov    QWORD PTR [rsp+0x28],0x311
   180d43ab9:	00 00 
   180d43abb:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180d43ac0:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   180d43ac5:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   180d43aca:	48 8d 05 cf 00 e1 01 	lea    rax,[rip+0x1e100cf]        # 0x182b53ba0
   180d43ad1:	48 8b f1             	mov    rsi,rcx
   180d43ad4:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   180d43ad9:	48 8d 15 d8 32 9f 02 	lea    rdx,[rip+0x29f32d8]        # 0x183736db8
   180d43ae0:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   180d43ae6:	48 8d 0d 83 12 ee 01 	lea    rcx,[rip+0x1ee1283]        # 0x182c24d70
   180d43aed:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   180d43af3:	33 ed                	xor    ebp,ebp
   180d43af5:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   180d43afa:	ff 15 10 f7 c5 01    	call   QWORD PTR [rip+0x1c5f710]        # 0x1829a3210
   180d43b00:	48 8b d8             	mov    rbx,rax
   180d43b03:	48 8b 05 f6 02 ae 02 	mov    rax,QWORD PTR [rip+0x2ae02f6]        # 0x183823e00
   180d43b0a:	8b 48 44             	mov    ecx,DWORD PTR [rax+0x44]
   180d43b0d:	39 8e 70 03 00 00    	cmp    DWORD PTR [rsi+0x370],ecx
   180d43b13:	0f 84 0c 02 00 00    	je     0x180d43d25
   180d43b19:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   180d43b1c:	89 8e 70 03 00 00    	mov    DWORD PTR [rsi+0x370],ecx
   180d43b22:	48 8b ce             	mov    rcx,rsi
   180d43b25:	ff 90 40 0f 00 00    	call   QWORD PTR [rax+0xf40]
   180d43b2b:	84 c0                	test   al,al
   180d43b2d:	0f 85 f2 01 00 00    	jne    0x180d43d25
   180d43b33:	f3 0f 10 0d bd 38 c9 	movss  xmm1,DWORD PTR [rip+0x1c938bd]        # 0x1829d73f8
   180d43b3a:	01 
   180d43b3b:	48 8d 8c 24 e8 00 00 	lea    rcx,[rsp+0xe8]
   180d43b42:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d43b43 <.text+0xd42b43>:
   180d43b43:	48 89 bc 24 f0 00 00 	mov    QWORD PTR [rsp+0xf0],rdi
   180d43b4a:	00 
   180d43b4b:	0f 29 b4 24 b0 00 00 	movaps XMMWORD PTR [rsp+0xb0],xmm6
   180d43b52:	00 
   180d43b53:	0f 29 bc 24 a0 00 00 	movaps XMMWORD PTR [rsp+0xa0],xmm7
   180d43b5a:	00 
   180d43b5b:	e8 b0 bc 50 ff       	call   0x18024f810
   180d43b60:	f3 0f 10 86 00 0f 00 	movss  xmm0,DWORD PTR [rsi+0xf00]
   180d43b67:	00 
   180d43b68:	0f 2e 00             	ucomiss xmm0,DWORD PTR [rax]
   180d43b6b:	7a 0c                	jp     0x180d43b79
   180d43b6d:	75 0a                	jne    0x180d43b79
   180d43b6f:	f3 0f 10 3d 99 37 c9 	movss  xmm7,DWORD PTR [rip+0x1c93799]        # 0x1829d7310
   180d43b76:	01 
   180d43b77:	eb 2b                	jmp    0x180d43ba4
   180d43b79:	48 8b 56 10          	mov    rdx,QWORD PTR [rsi+0x10]
   180d43b7d:	48 8d 8c 24 e0 00 00 	lea    rcx,[rsp+0xe0]
   180d43b84:	00 
   180d43b85:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d43b88:	e8 93 a7 cc ff       	call   0x180a0e320
   180d43b8d:	48 8d 96 00 0f 00 00 	lea    rdx,[rsi+0xf00]
   180d43b94:	48 8d 8c 24 e0 00 00 	lea    rcx,[rsp+0xe0]
   180d43b9b:	00 
   180d43b9c:	e8 cf e4 50 ff       	call   0x180252070
   180d43ba1:	0f 28 f8             	movaps xmm7,xmm0
   180d43ba4:	48 8b 56 10          	mov    rdx,QWORD PTR [rsi+0x10]
   180d43ba8:	48 8d 8c 24 e0 00 00 	lea    rcx,[rsp+0xe0]
   180d43baf:	00 
   180d43bb0:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d43bb3:	e8 68 a7 cc ff       	call   0x180a0e320
   180d43bb8:	f3 0f 10 8c 24 e0 00 	movss  xmm1,DWORD PTR [rsp+0xe0]
   180d43bbf:	00 00 
   180d43bc1:	48 8b 8e e0 03 00 00 	mov    rcx,QWORD PTR [rsi+0x3e0]
   180d43bc8:	f3 0f 11 8e 00 0f 00 	movss  DWORD PTR [rsi+0xf00],xmm1
   180d43bcf:	00 
   180d43bd0:	e8 9b 5c e7 ff       	call   0x180bb9870
   180d43bd5:	0f 28 f0             	movaps xmm6,xmm0
   180d43bd8:	f3 0f 59 f7          	mulss  xmm6,xmm7
   180d43bdc:	0f 57 ff             	xorps  xmm7,xmm7
   180d43bdf:	0f 2f fe             	comiss xmm7,xmm6
   180d43be2:	0f 83 25 01 00 00    	jae    0x180d43d0d
   180d43be8:	48 8b ce             	mov    rcx,rsi
   180d43beb:	40 88 ae 7c 15 00 00 	mov    BYTE PTR [rsi+0x157c],bpl
   180d43bf2:	e8 59 f0 8a ff       	call   0x1805f2c50
   180d43bf7:	0f 28 05 c2 a7 77 03 	movaps xmm0,XMMWORD PTR [rip+0x377a7c2]        # 0x1844be3c0
   180d43bfe:	48 85 c0             	test   rax,rax
   180d43c01:	0f 28 0d c8 a7 77 03 	movaps xmm1,XMMWORD PTR [rip+0x377a7c8]        # 0x1844be3d0
   180d43c08:	f3 0f 11 74 24 60    	movss  DWORD PTR [rsp+0x60],xmm6
   180d43c0e:	48 8d 48 b8          	lea    rcx,[rax-0x48]
   180d43c12:	0f 29 44 24 70       	movaps XMMWORD PTR [rsp+0x70],xmm0
   180d43c17:	48 0f 44 cd          	cmove  rcx,rbp
   180d43c1b:	0f 29 8c 24 80 00 00 	movaps XMMWORD PTR [rsp+0x80],xmm1
   180d43c22:	00 
   180d43c23:	89 ac 24 98 00 00 00 	mov    DWORD PTR [rsp+0x98],ebp
   180d43c2a:	48 8d 41 50          	lea    rax,[rcx+0x50]
   180d43c2e:	48 89 84 24 90 00 00 	mov    QWORD PTR [rsp+0x90],rax
   180d43c35:	00 
   180d43c36:	e8 f5 d0 93 ff       	call   0x180680d30
   180d43c3b:	33 d2                	xor    edx,edx
   180d43c3d:	48 8b b8 f8 0e 00 00 	mov    rdi,QWORD PTR [rax+0xef8]
   180d43c44:	48 8b cf             	mov    rcx,rdi
   180d43c47:	e8 64 76 90 ff       	call   0x18064b2b0
   180d43c4c:	85 c0                	test   eax,eax
   180d43c4e:	79 05                	jns    0x180d43c55
   180d43c50:	48 8b cd             	mov    rcx,rbp
   180d43c53:	eb 0f                	jmp    0x180d43c64
   180d43c55:	48 63 c8             	movsxd rcx,eax
   180d43c58:	48 8b 47 70          	mov    rax,QWORD PTR [rdi+0x70]
   180d43c5c:	48 c1 e1 05          	shl    rcx,0x5
   180d43c60:	48 8b 0c 01          	mov    rcx,QWORD PTR [rcx+rax*1]
   180d43c64:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d43c67:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   180d43c6c:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180d43c71:	ff 90 e0 00 00 00    	call   QWORD PTR [rax+0xe0]
   180d43c77:	48 8b ce             	mov    rcx,rsi
   180d43c7a:	e8 61 b8 0d 00       	call   0x180e1f4e0
   180d43c7f:	3c 09                	cmp    al,0x9
   180d43c81:	75 7e                	jne    0x180d43d01
   180d43c83:	48 8b ce             	mov    rcx,rsi
   180d43c86:	e8 c5 ef 8a ff       	call   0x1805f2c50
   180d43c8b:	48 85 c0             	test   rax,rax
   180d43c8e:	48 8d 48 b8          	lea    rcx,[rax-0x48]
   180d43c92:	48 0f 44 cd          	cmove  rcx,rbp
   180d43c96:	e8 25 66 00 00       	call   0x180d4a2c0
   180d43c9b:	84 c0                	test   al,al
   180d43c9d:	74 62                	je     0x180d43d01
   180d43c9f:	0f 28 ce             	movaps xmm1,xmm6
   180d43ca2:	48 8b ce             	mov    rcx,rsi
   180d43ca5:	e8 e6 fa ff ff       	call   0x180d43790
   180d43caa:	48 8b 96 10 0b 00 00 	mov    rdx,QWORD PTR [rsi+0xb10]
   180d43cb1:	8b 8e 08 0b 00 00    	mov    ecx,DWORD PTR [rsi+0xb08]
   180d43cb7:	e8 f4 3b 96 01       	call   0x1826a78b0
   180d43cbc:	48 85 c0             	test   rax,rax
   180d43cbf:	74 40                	je     0x180d43d01
   180d43cc1:	48 8b 96 10 0b 00 00 	mov    rdx,QWORD PTR [rsi+0xb10]
   180d43cc8:	8b 8e 08 0b 00 00    	mov    ecx,DWORD PTR [rsi+0xb08]
   180d43cce:	e8 dd 3b 96 01       	call   0x1826a78b0
   180d43cd3:	48 8b ce             	mov    rcx,rsi
   180d43cd6:	48 8b f8             	mov    rdi,rax
   180d43cd9:	e8 b2 8e 0d 00       	call   0x180e1cb90
   180d43cde:	0f 57 d2             	xorps  xmm2,xmm2
   180d43ce1:	48 8b d0             	mov    rdx,rax
   180d43ce4:	48 8b cf             	mov    rcx,rdi
   180d43ce7:	e8 44 f5 93 ff       	call   0x180683230
   180d43cec:	84 c0                	test   al,al
   180d43cee:	75 11                	jne    0x180d43d01
   180d43cf0:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   180d43cf3:	45 33 c0             	xor    r8d,r8d
   180d43cf6:	33 d2                	xor    edx,edx
   180d43cf8:	48 8b ce             	mov    rcx,rsi
   180d43cfb:	ff 90 e8 0a 00 00    	call   QWORD PTR [rax+0xae8]
   180d43d01:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   180d43d04:	48 8b ce             	mov    rcx,rsi
   180d43d07:	ff 90 38 0f 00 00    	call   QWORD PTR [rax+0xf38]
   180d43d0d:	0f 28 b4 24 b0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xb0]
   180d43d14:	00 
   180d43d15:	48 8b bc 24 f0 00 00 	mov    rdi,QWORD PTR [rsp+0xf0]
   180d43d1c:	00 
   180d43d1d:	0f 28 bc 24 a0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xa0]
   180d43d24:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d43d25 <.text+0xd42d25>:
   180d43d25:	ff d3                	call   rbx
   180d43d27:	48 81 c4 c0 00 00 00 	add    rsp,0xc0
   180d43d2e:	5e                   	pop    rsi
   180d43d2f:	5d                   	pop    rbp
   180d43d30:	5b                   	pop    rbx
   180d43d31:	c3                   	ret
