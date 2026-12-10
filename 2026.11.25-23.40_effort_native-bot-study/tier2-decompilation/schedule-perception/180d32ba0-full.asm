
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d32ba0 <.text+0xd31ba0>:
   180d32ba0:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   180d32ba5:	48 89 54 24 10       	mov    QWORD PTR [rsp+0x10],rdx
   180d32baa:	55                   	push   rbp
   180d32bab:	56                   	push   rsi
   180d32bac:	57                   	push   rdi
   180d32bad:	41 54                	push   r12
   180d32baf:	41 55                	push   r13
   180d32bb1:	41 56                	push   r14
   180d32bb3:	41 57                	push   r15
   180d32bb5:	48 8d ac 24 60 ff ff 	lea    rbp,[rsp-0xa0]
   180d32bbc:	ff 
   180d32bbd:	48 81 ec a0 01 00 00 	sub    rsp,0x1a0
   180d32bc4:	48 8d 05 75 20 ef 01 	lea    rax,[rip+0x1ef2075]        # 0x182c24c40
   180d32bcb:	48 c7 44 24 40 78 04 	mov    QWORD PTR [rsp+0x40],0x478
   180d32bd2:	00 00 
   180d32bd4:	48 89 44 24 38       	mov    QWORD PTR [rsp+0x38],rax
   180d32bd9:	4c 8d 45 b0          	lea    r8,[rbp-0x50]
   180d32bdd:	0f 10 44 24 38       	movups xmm0,XMMWORD PTR [rsp+0x38]
   180d32be2:	48 8d 05 e7 21 ef 01 	lea    rax,[rip+0x1ef21e7]        # 0x182c24dd0
   180d32be9:	4c 8b ea             	mov    r13,rdx
   180d32bec:	48 89 44 24 48       	mov    QWORD PTR [rsp+0x48],rax
   180d32bf1:	48 8d 15 d0 41 a0 02 	lea    rdx,[rip+0x2a041d0]        # 0x183736dc8
   180d32bf8:	f2 0f 10 4c 24 48    	movsd  xmm1,QWORD PTR [rsp+0x48]
   180d32bfe:	4c 8b f1             	mov    r14,rcx
   180d32c01:	48 8d 0d d8 21 ef 01 	lea    rcx,[rip+0x1ef21d8]        # 0x182c24de0
   180d32c08:	f2 0f 11 4d c0       	movsd  QWORD PTR [rbp-0x40],xmm1
   180d32c0d:	45 33 ff             	xor    r15d,r15d
   180d32c10:	0f 29 45 b0          	movaps XMMWORD PTR [rbp-0x50],xmm0
   180d32c14:	ff 15 f6 05 c7 01    	call   QWORD PTR [rip+0x1c705f6]        # 0x1829a3210
   180d32c1a:	49 8b 56 10          	mov    rdx,QWORD PTR [r14+0x10]
   180d32c1e:	48 8d 8d e0 00 00 00 	lea    rcx,[rbp+0xe0]
   180d32c25:	48 8b d8             	mov    rbx,rax
   180d32c28:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d32c2b:	e8 f0 b6 cd ff       	call   0x180a0e320
   180d32c30:	49 8d be 88 16 00 00 	lea    rdi,[r14+0x1688]
   180d32c37:	ff 15 6b f7 c6 01    	call   QWORD PTR [rip+0x1c6f76b]        # 0x1829a23a8
   180d32c3d:	8b d0                	mov    edx,eax
   180d32c3f:	41 b8 03 00 00 00    	mov    r8d,0x3
   180d32c45:	39 47 08             	cmp    DWORD PTR [rdi+0x8],eax
   180d32c48:	75 06                	jne    0x180d32c50
   180d32c4a:	66 ff 47 04          	inc    WORD PTR [rdi+0x4]
   180d32c4e:	eb 21                	jmp    0x180d32c71
   180d32c50:	8b 07                	mov    eax,DWORD PTR [rdi]
   180d32c52:	85 c0                	test   eax,eax
   180d32c54:	75 12                	jne    0x180d32c68
   180d32c56:	f0 44 0f b1 07       	lock cmpxchg DWORD PTR [rdi],r8d
   180d32c5b:	75 0b                	jne    0x180d32c68
   180d32c5d:	66 c7 47 04 01 00    	mov    WORD PTR [rdi+0x4],0x1
   180d32c63:	89 57 08             	mov    DWORD PTR [rdi+0x8],edx
   180d32c66:	eb 09                	jmp    0x180d32c71
   180d32c68:	48 8b cf             	mov    rcx,rdi
   180d32c6b:	ff 15 0f 05 c7 01    	call   QWORD PTR [rip+0x1c7050f]        # 0x1829a3180
   180d32c71:	49 8d b6 38 16 00 00 	lea    rsi,[r14+0x1638]
   180d32c78:	b9 ff 7f 00 00       	mov    ecx,0x7fff
   180d32c7d:	4d 85 ed             	test   r13,r13
   180d32c80:	74 2f                	je     0x180d32cb1
   180d32c82:	49 8b 45 10          	mov    rax,QWORD PTR [r13+0x10]
   180d32c86:	48 85 c0             	test   rax,rax
   180d32c89:	74 26                	je     0x180d32cb1
   180d32c8b:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   180d32c8e:	44 8b c2             	mov    r8d,edx
   180d32c91:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   180d32c94:	83 e0 01             	and    eax,0x1
   180d32c97:	41 c1 e8 0f          	shr    r8d,0xf
   180d32c9b:	44 2b c0             	sub    r8d,eax
   180d32c9e:	8b c2                	mov    eax,edx
   180d32ca0:	23 c1                	and    eax,ecx
   180d32ca2:	41 c1 e0 0f          	shl    r8d,0xf
   180d32ca6:	83 fa ff             	cmp    edx,0xffffffff
   180d32ca9:	0f 45 c8             	cmovne ecx,eax
   180d32cac:	44 0b c1             	or     r8d,ecx
   180d32caf:	eb 06                	jmp    0x180d32cb7
   180d32cb1:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
   180d32cb7:	48 8d 95 f8 00 00 00 	lea    rdx,[rbp+0xf8]
   180d32cbe:	44 89 85 f8 00 00 00 	mov    DWORD PTR [rbp+0xf8],r8d
   180d32cc5:	48 8b ce             	mov    rcx,rsi
   180d32cc8:	e8 d3 04 00 00       	call   0x180d331a0
   180d32ccd:	83 f8 ff             	cmp    eax,0xffffffff
   180d32cd0:	0f 84 9b 00 00 00    	je     0x180d32d71
   180d32cd6:	48 8b 0d eb d8 04 03 	mov    rcx,QWORD PTR [rip+0x304d8eb]        # 0x183d805c8
   180d32cdd:	49 8b d7             	mov    rdx,r15
   180d32ce0:	f3 0f 10 41 58       	movss  xmm0,DWORD PTR [rcx+0x58]
   180d32ce5:	41 8b 8e 64 16 00 00 	mov    ecx,DWORD PTR [r14+0x1664]
   180d32cec:	81 e1 ff ff ff 7f    	and    ecx,0x7fffffff
   180d32cf2:	74 07                	je     0x180d32cfb
   180d32cf4:	49 8b 96 68 16 00 00 	mov    rdx,QWORD PTR [r14+0x1668]
   180d32cfb:	f3 0f 10 8d e0 00 00 	movss  xmm1,DWORD PTR [rbp+0xe0]
   180d32d02:	00 
   180d32d03:	4c 63 e0             	movsxd r12,eax
   180d32d06:	4d 03 e4             	add    r12,r12
   180d32d09:	f3 42 0f 58 44 e2 04 	addss  xmm0,DWORD PTR [rdx+r12*8+0x4]
   180d32d10:	0f 2f c8             	comiss xmm1,xmm0
   180d32d13:	0f 87 b0 00 00 00    	ja     0x180d32dc9
   180d32d19:	0f 2f c1             	comiss xmm0,xmm1
   180d32d1c:	76 04                	jbe    0x180d32d22
   180d32d1e:	b0 01                	mov    al,0x1
   180d32d20:	eb 0d                	jmp    0x180d32d2f
   180d32d22:	0f 2e c1             	ucomiss xmm0,xmm1
   180d32d25:	7a 06                	jp     0x180d32d2d
   180d32d27:	75 04                	jne    0x180d32d2d
   180d32d29:	32 c0                	xor    al,al
   180d32d2b:	eb 02                	jmp    0x180d32d2f
   180d32d2d:	b0 80                	mov    al,0x80
   180d32d2f:	84 c0                	test   al,al
   180d32d31:	0f 8e 92 00 00 00    	jle    0x180d32dc9
   180d32d37:	49 8b c7             	mov    rax,r15
   180d32d3a:	85 c9                	test   ecx,ecx
   180d32d3c:	74 07                	je     0x180d32d45
   180d32d3e:	49 8b 86 68 16 00 00 	mov    rax,QWORD PTR [r14+0x1668]
   180d32d45:	46 0f b6 64 e0 08    	movzx  r12d,BYTE PTR [rax+r12*8+0x8]
   180d32d4b:	41 bd ff ff 00 00    	mov    r13d,0xffff
   180d32d51:	66 44 01 6f 04       	add    WORD PTR [rdi+0x4],r13w
   180d32d56:	0f 85 da 03 00 00    	jne    0x180d33136
   180d32d5c:	44 89 7f 08          	mov    DWORD PTR [rdi+0x8],r15d
   180d32d60:	b8 fd ff ff ff       	mov    eax,0xfffffffd
   180d32d65:	f0 0f c1 07          	lock xadd DWORD PTR [rdi],eax
   180d32d69:	83 c0 fd             	add    eax,0xfffffffd
   180d32d6c:	e9 ba 03 00 00       	jmp    0x180d3312b
   180d32d71:	41 83 be 74 16 00 00 	cmp    DWORD PTR [r14+0x1674],0x10
   180d32d78:	10 
   180d32d79:	7c 4e                	jl     0x180d32dc9
   180d32d7b:	44 39 7e 3c          	cmp    DWORD PTR [rsi+0x3c],r15d
   180d32d7f:	7e 48                	jle    0x180d32dc9
   180d32d81:	8b 06                	mov    eax,DWORD PTR [rsi]
   180d32d83:	48 8d 4e 10          	lea    rcx,[rsi+0x10]
   180d32d87:	33 d2                	xor    edx,edx
   180d32d89:	89 46 40             	mov    DWORD PTR [rsi+0x40],eax
   180d32d8c:	44 89 7e 3c          	mov    DWORD PTR [rsi+0x3c],r15d
   180d32d90:	c7 46 38 ff ff ff ff 	mov    DWORD PTR [rsi+0x38],0xffffffff
   180d32d97:	c7 46 44 ff ff ff ff 	mov    DWORD PTR [rsi+0x44],0xffffffff
   180d32d9e:	ff 15 ec 04 c7 01    	call   QWORD PTR [rip+0x1c704ec]        # 0x1829a3290
   180d32da4:	f7 46 04 ff ff ff 7f 	test   DWORD PTR [rsi+0x4],0x7fffffff
   180d32dab:	49 8b cf             	mov    rcx,r15
   180d32dae:	74 04                	je     0x180d32db4
   180d32db0:	48 8b 4e 08          	mov    rcx,QWORD PTR [rsi+0x8]
   180d32db4:	4c 63 06             	movsxd r8,DWORD PTR [rsi]
   180d32db7:	ba ff 00 00 00       	mov    edx,0xff
   180d32dbc:	49 c1 e0 02          	shl    r8,0x2
   180d32dc0:	e8 db 89 be 01       	call   0x18291b7a0
   180d32dc5:	44 89 7e 28          	mov    DWORD PTR [rsi+0x28],r15d
   180d32dc9:	66 83 6f 04 01       	sub    WORD PTR [rdi+0x4],0x1
   180d32dce:	41 bf fd ff ff ff    	mov    r15d,0xfffffffd

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d32dd4 <.text+0xd31dd4>:
   180d32dd4:	0f 29 b4 24 90 01 00 	movaps XMMWORD PTR [rsp+0x190],xmm6
   180d32ddb:	00 
   180d32ddc:	75 1a                	jne    0x180d32df8
   180d32dde:	33 c0                	xor    eax,eax
   180d32de0:	89 47 08             	mov    DWORD PTR [rdi+0x8],eax
   180d32de3:	41 8b c7             	mov    eax,r15d
   180d32de6:	f0 0f c1 07          	lock xadd DWORD PTR [rdi],eax
   180d32dea:	83 c0 fd             	add    eax,0xfffffffd
   180d32ded:	74 09                	je     0x180d32df8
   180d32def:	48 8b cf             	mov    rcx,rdi
   180d32df2:	ff 15 90 03 c7 01    	call   QWORD PTR [rip+0x1c70390]        # 0x1829a3188
   180d32df8:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180d32dfb:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   180d32e00:	49 8b ce             	mov    rcx,r14
   180d32e03:	45 32 e4             	xor    r12b,r12b
   180d32e06:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180d32e0c:	49 8b 45 00          	mov    rax,QWORD PTR [r13+0x0]
   180d32e10:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   180d32e15:	49 8b cd             	mov    rcx,r13
   180d32e18:	ff 90 c8 02 00 00    	call   QWORD PTR [rax+0x2c8]
   180d32e1e:	49 8b 45 00          	mov    rax,QWORD PTR [r13+0x0]
   180d32e22:	49 8b cd             	mov    rcx,r13
   180d32e25:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   180d32e2b:	49 8b 8e 20 03 00 00 	mov    rcx,QWORD PTR [r14+0x320]
   180d32e32:	84 c0                	test   al,al
   180d32e34:	74 0a                	je     0x180d32e40
   180d32e36:	f3 0f 10 81 24 03 00 	movss  xmm0,DWORD PTR [rcx+0x324]
   180d32e3d:	00 
   180d32e3e:	eb 08                	jmp    0x180d32e48
   180d32e40:	f3 0f 10 81 28 03 00 	movss  xmm0,DWORD PTR [rcx+0x328]
   180d32e47:	00 
   180d32e48:	f3 0f 10 54 24 38    	movss  xmm2,DWORD PTR [rsp+0x38]
   180d32e4e:	f3 0f 5c 54 24 50    	subss  xmm2,DWORD PTR [rsp+0x50]
   180d32e54:	f3 0f 10 4c 24 40    	movss  xmm1,DWORD PTR [rsp+0x40]
   180d32e5a:	f3 0f 5c 4c 24 58    	subss  xmm1,DWORD PTR [rsp+0x58]
   180d32e60:	f3 0f 10 74 24 3c    	movss  xmm6,DWORD PTR [rsp+0x3c]
   180d32e66:	f3 0f 5c 74 24 54    	subss  xmm6,DWORD PTR [rsp+0x54]
   180d32e6c:	f3 0f 59 d2          	mulss  xmm2,xmm2
   180d32e70:	f3 0f 59 c9          	mulss  xmm1,xmm1
   180d32e74:	f3 0f 59 f6          	mulss  xmm6,xmm6
   180d32e78:	f3 0f 58 f2          	addss  xmm6,xmm2
   180d32e7c:	f3 0f 58 f1          	addss  xmm6,xmm1
   180d32e80:	e8 cb 39 9a ff       	call   0x1806d6850
   180d32e85:	0f 2f c6             	comiss xmm0,xmm6
   180d32e88:	41 bd ff ff 00 00    	mov    r13d,0xffff
   180d32e8e:	0f 28 b4 24 90 01 00 	movaps xmm6,XMMWORD PTR [rsp+0x190]
   180d32e95:	00 
   180d32e96:	0f 82 83 01 00 00    	jb     0x180d3301f

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d32e9c <.text+0xd31e9c>:
   180d32e9c:	0f b6 45 99          	movzx  eax,BYTE PTR [rbp-0x67]
   180d32ea0:	45 33 e4             	xor    r12d,r12d
   180d32ea3:	24 c9                	and    al,0xc9
   180d32ea5:	4c 89 64 24 78       	mov    QWORD PTR [rsp+0x78],r12
   180d32eaa:	0c 49                	or     al,0x49
   180d32eac:	c7 45 84 ff ff ff ff 	mov    DWORD PTR [rbp-0x7c],0xffffffff
   180d32eb3:	88 45 99             	mov    BYTE PTR [rbp-0x67],al
   180d32eb6:	49 8b ce             	mov    rcx,r14
   180d32eb9:	48 8d 05 c0 65 c9 01 	lea    rax,[rip+0x1c965c0]        # 0x1829c9480
   180d32ec0:	c7 45 8c ff ff ff ff 	mov    DWORD PTR [rbp-0x74],0xffffffff
   180d32ec7:	48 89 44 24 60       	mov    QWORD PTR [rsp+0x60],rax
   180d32ecc:	c7 45 92 00 00 ff ff 	mov    DWORD PTR [rbp-0x6e],0xffff0000
   180d32ed3:	66 c7 45 96 00 0f    	mov    WORD PTR [rbp-0x6a],0xf00
   180d32ed9:	44 88 65 a0          	mov    BYTE PTR [rbp-0x60],r12b
   180d32edd:	c6 45 98 03          	mov    BYTE PTR [rbp-0x68],0x3
   180d32ee1:	48 c7 44 24 68 41 10 	mov    QWORD PTR [rsp+0x68],0x1041
   180d32ee8:	00 00 
   180d32eea:	e8 81 f0 f1 00       	call   0x181c51f70
   180d32eef:	49 8b ce             	mov    rcx,r14
   180d32ef2:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
   180d32ef5:	e8 d6 b5 f2 00       	call   0x181c5e4d0
   180d32efa:	66 89 45 90          	mov    WORD PTR [rbp-0x70],ax
   180d32efe:	49 8b ce             	mov    rcx,r14
   180d32f01:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180d32f04:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180d32f0a:	48 85 c0             	test   rax,rax
   180d32f0d:	74 19                	je     0x180d32f28
   180d32f0f:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180d32f12:	49 8b ce             	mov    rcx,r14
   180d32f15:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180d32f1b:	f6 40 5a 04          	test   BYTE PTR [rax+0x5a],0x4
   180d32f1f:	74 07                	je     0x180d32f28
   180d32f21:	b8 ff ff ff ff       	mov    eax,0xffffffff
   180d32f26:	eb 60                	jmp    0x180d32f88
   180d32f28:	41 8b 8e ec 03 00 00 	mov    ecx,DWORD PTR [r14+0x3ec]
   180d32f2f:	83 f9 ff             	cmp    ecx,0xffffffff
   180d32f32:	74 4c                	je     0x180d32f80
   180d32f34:	4c 8b 05 15 90 c9 02 	mov    r8,QWORD PTR [rip+0x2c99015]        # 0x1839cbf50
   180d32f3b:	4d 85 c0             	test   r8,r8
   180d32f3e:	74 40                	je     0x180d32f80
   180d32f40:	83 f9 fe             	cmp    ecx,0xfffffffe
   180d32f43:	74 2e                	je     0x180d32f73
   180d32f45:	8b c1                	mov    eax,ecx
   180d32f47:	25 ff 7f 00 00       	and    eax,0x7fff
   180d32f4c:	8b d0                	mov    edx,eax
   180d32f4e:	48 c1 e8 09          	shr    rax,0x9
   180d32f52:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180d32f56:	4d 85 c9             	test   r9,r9
   180d32f59:	74 18                	je     0x180d32f73
   180d32f5b:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180d32f61:	48 6b c2 70          	imul   rax,rdx,0x70
   180d32f65:	49 03 c1             	add    rax,r9
   180d32f68:	74 09                	je     0x180d32f73
   180d32f6a:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180d32f6d:	49 0f 45 c4          	cmovne rax,r12
   180d32f71:	eb 03                	jmp    0x180d32f76
   180d32f73:	49 8b c4             	mov    rax,r12
   180d32f76:	48 85 c0             	test   rax,rax
   180d32f79:	74 05                	je     0x180d32f80
   180d32f7b:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d32f7e:	eb 03                	jmp    0x180d32f83
   180d32f80:	49 8b cc             	mov    rcx,r12
   180d32f83:	e8 e8 ef f1 00       	call   0x181c51f70
   180d32f88:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
   180d32f8b:	48 8d 4d 00          	lea    rcx,[rbp+0x0]
   180d32f8f:	48 b8 00 00 00 00 00 	movabs rax,0x8000000000000
   180d32f96:	00 08 00 
   180d32f99:	48 89 44 24 70       	mov    QWORD PTR [rsp+0x70],rax
   180d32f9e:	e8 cd c3 51 ff       	call   0x18024f370
   180d32fa3:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
   180d32fa7:	4c 89 65 20          	mov    QWORD PTR [rbp+0x20],r12
   180d32fab:	4c 89 65 28          	mov    QWORD PTR [rbp+0x28],r12
   180d32faf:	4c 89 65 30          	mov    QWORD PTR [rbp+0x30],r12
   180d32fb3:	c7 45 44 00 00 00 07 	mov    DWORD PTR [rbp+0x44],0x7000000
   180d32fba:	44 89 65 38          	mov    DWORD PTR [rbp+0x38],r12d
   180d32fbe:	c7 45 3c ff ff ff ff 	mov    DWORD PTR [rbp+0x3c],0xffffffff
   180d32fc5:	44 89 65 40          	mov    DWORD PTR [rbp+0x40],r12d
   180d32fc9:	48 c7 85 80 00 00 00 	mov    QWORD PTR [rbp+0x80],0xffffffffffffffff
   180d32fd0:	ff ff ff ff 
   180d32fd4:	e8 d7 8e 8d 01       	call   0x18260beb0
   180d32fd9:	48 8b 0d 30 d0 ad 02 	mov    rcx,QWORD PTR [rip+0x2add030]        # 0x183810010
   180d32fe0:	48 8d 45 d0          	lea    rax,[rbp-0x30]
   180d32fe4:	4c 8d 4c 24 60       	lea    r9,[rsp+0x60]
   180d32fe9:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180d32fee:	4c 8d 44 24 50       	lea    r8,[rsp+0x50]
   180d32ff3:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   180d32ff8:	e8 e3 65 51 ff       	call   0x1802495e0
   180d32ffd:	4c 8b b5 e8 00 00 00 	mov    r14,QWORD PTR [rbp+0xe8]
   180d33004:	4c 39 75 d8          	cmp    QWORD PTR [rbp-0x28],r14
   180d33008:	74 10                	je     0x180d3301a
   180d3300a:	f3 0f 10 45 7c       	movss  xmm0,DWORD PTR [rbp+0x7c]
   180d3300f:	0f 2e 05 3e 43 ca 01 	ucomiss xmm0,DWORD PTR [rip+0x1ca433e]        # 0x1829d7354
   180d33016:	7a 0e                	jp     0x180d33026
   180d33018:	75 0c                	jne    0x180d33026
   180d3301a:	41 b4 01             	mov    r12b,0x1
   180d3301d:	eb 07                	jmp    0x180d33026
   180d3301f:	4c 8b b5 e8 00 00 00 	mov    r14,QWORD PTR [rbp+0xe8]
   180d33026:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   180d3302b:	e8 f0 c7 51 ff       	call   0x18024f820
   180d33030:	f3 0f 10 85 e0 00 00 	movss  xmm0,DWORD PTR [rbp+0xe0]
   180d33037:	00 
   180d33038:	f3 0f 11 44 24 30    	movss  DWORD PTR [rsp+0x30],xmm0
   180d3303e:	44 88 64 24 34       	mov    BYTE PTR [rsp+0x34],r12b
   180d33043:	ff 15 5f f3 c6 01    	call   QWORD PTR [rip+0x1c6f35f]        # 0x1829a23a8
   180d33049:	8b d0                	mov    edx,eax
   180d3304b:	39 47 08             	cmp    DWORD PTR [rdi+0x8],eax
   180d3304e:	75 06                	jne    0x180d33056
   180d33050:	66 ff 47 04          	inc    WORD PTR [rdi+0x4]
   180d33054:	eb 25                	jmp    0x180d3307b
   180d33056:	8b 07                	mov    eax,DWORD PTR [rdi]
   180d33058:	85 c0                	test   eax,eax
   180d3305a:	75 16                	jne    0x180d33072
   180d3305c:	b9 03 00 00 00       	mov    ecx,0x3
   180d33061:	f0 0f b1 0f          	lock cmpxchg DWORD PTR [rdi],ecx
   180d33065:	75 0b                	jne    0x180d33072
   180d33067:	66 c7 47 04 01 00    	mov    WORD PTR [rdi+0x4],0x1
   180d3306d:	89 57 08             	mov    DWORD PTR [rdi+0x8],edx
   180d33070:	eb 09                	jmp    0x180d3307b
   180d33072:	48 8b cf             	mov    rcx,rdi
   180d33075:	ff 15 05 01 c7 01    	call   QWORD PTR [rip+0x1c70105]        # 0x1829a3180
   180d3307b:	49 8b 46 10          	mov    rax,QWORD PTR [r14+0x10]
   180d3307f:	48 85 c0             	test   rax,rax
   180d33082:	74 2a                	je     0x180d330ae
   180d33084:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   180d33087:	41 b8 ff 7f 00 00    	mov    r8d,0x7fff
   180d3308d:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   180d33090:	8b d1                	mov    edx,ecx
   180d33092:	83 e0 01             	and    eax,0x1
   180d33095:	c1 ea 0f             	shr    edx,0xf
   180d33098:	2b d0                	sub    edx,eax
   180d3309a:	8b c1                	mov    eax,ecx
   180d3309c:	41 23 c0             	and    eax,r8d
   180d3309f:	c1 e2 0f             	shl    edx,0xf
   180d330a2:	83 f9 ff             	cmp    ecx,0xffffffff
   180d330a5:	44 0f 45 c0          	cmovne r8d,eax
   180d330a9:	41 0b d0             	or     edx,r8d
   180d330ac:	eb 05                	jmp    0x180d330b3
   180d330ae:	ba ff ff ff ff       	mov    edx,0xffffffff
   180d330b3:	89 95 e8 00 00 00    	mov    DWORD PTR [rbp+0xe8],edx
   180d330b9:	4c 8d 85 f8 00 00 00 	lea    r8,[rbp+0xf8]
   180d330c0:	48 8d 95 e8 00 00 00 	lea    rdx,[rbp+0xe8]
   180d330c7:	45 33 c9             	xor    r9d,r9d
   180d330ca:	48 8b ce             	mov    rcx,rsi
   180d330cd:	e8 6e 75 00 00       	call   0x180d3a640
   180d330d2:	8b 4e 2c             	mov    ecx,DWORD PTR [rsi+0x2c]
   180d330d5:	0f ba f1 1f          	btr    ecx,0x1f
   180d330d9:	83 f8 ff             	cmp    eax,0xffffffff
   180d330dc:	74 14                	je     0x180d330f2
   180d330de:	85 c9                	test   ecx,ecx
   180d330e0:	75 07                	jne    0x180d330e9
   180d330e2:	33 d2                	xor    edx,edx
   180d330e4:	48 63 c8             	movsxd rcx,eax
   180d330e7:	eb 1e                	jmp    0x180d33107
   180d330e9:	48 8b 56 30          	mov    rdx,QWORD PTR [rsi+0x30]
   180d330ed:	48 63 c8             	movsxd rcx,eax
   180d330f0:	eb 15                	jmp    0x180d33107
   180d330f2:	85 c9                	test   ecx,ecx
   180d330f4:	75 06                	jne    0x180d330fc
   180d330f6:	33 c0                	xor    eax,eax
   180d330f8:	8b d0                	mov    edx,eax
   180d330fa:	eb 04                	jmp    0x180d33100
   180d330fc:	48 8b 56 30          	mov    rdx,QWORD PTR [rsi+0x30]
   180d33100:	48 63 8d f8 00 00 00 	movsxd rcx,DWORD PTR [rbp+0xf8]
   180d33107:	48 8b 44 24 30       	mov    rax,QWORD PTR [rsp+0x30]
   180d3310c:	48 03 c9             	add    rcx,rcx
   180d3310f:	48 89 44 ca 04       	mov    QWORD PTR [rdx+rcx*8+0x4],rax
   180d33114:	66 44 01 6f 04       	add    WORD PTR [rdi+0x4],r13w
   180d33119:	75 1b                	jne    0x180d33136
   180d3311b:	33 c0                	xor    eax,eax
   180d3311d:	89 47 08             	mov    DWORD PTR [rdi+0x8],eax
   180d33120:	f0 44 0f c1 3f       	lock xadd DWORD PTR [rdi],r15d
   180d33125:	41 8d 57 fd          	lea    edx,[r15-0x3]
   180d33129:	85 d2                	test   edx,edx
   180d3312b:	74 09                	je     0x180d33136
   180d3312d:	48 8b cf             	mov    rcx,rdi
   180d33130:	ff 15 52 00 c7 01    	call   QWORD PTR [rip+0x1c70052]        # 0x1829a3188
   180d33136:	ff d3                	call   rbx
   180d33138:	48 8b 9c 24 f0 01 00 	mov    rbx,QWORD PTR [rsp+0x1f0]
   180d3313f:	00 
   180d33140:	41 0f b6 c4          	movzx  eax,r12b
   180d33144:	48 81 c4 a0 01 00 00 	add    rsp,0x1a0
   180d3314b:	41 5f                	pop    r15
   180d3314d:	41 5e                	pop    r14
   180d3314f:	41 5d                	pop    r13
   180d33151:	41 5c                	pop    r12
   180d33153:	5f                   	pop    rdi
   180d33154:	5e                   	pop    rsi
   180d33155:	5d                   	pop    rbp
   180d33156:	c3                   	ret
