
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0ce0 <.text+0x5dfce0>:
   1805e0ce0:	48 8b c4             	mov    rax,rsp
   1805e0ce3:	53                   	push   rbx
   1805e0ce4:	57                   	push   rdi
   1805e0ce5:	48 81 ec 98 00 00 00 	sub    rsp,0x98

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0cec <.text+0x5dfcec>:
   1805e0cec:	48 89 68 18          	mov    QWORD PTR [rax+0x18],rbp
   1805e0cf0:	48 8b d9             	mov    rbx,rcx
   1805e0cf3:	48 63 a9 28 0c 00 00 	movsxd rbp,DWORD PTR [rcx+0xc28]
   1805e0cfa:	4c 89 70 e8          	mov    QWORD PTR [rax-0x18],r14
   1805e0cfe:	45 33 f6             	xor    r14d,r14d
   1805e0d01:	48 85 ed             	test   rbp,rbp
   1805e0d04:	0f 8e ad 00 00 00    	jle    0x1805e0db7
   1805e0d0a:	4c 8b 0d 3f b2 3e 03 	mov    r9,QWORD PTR [rip+0x33eb23f]        # 0x1839cbf50
   1805e0d11:	41 8b fe             	mov    edi,r14d

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0d14 <.text+0x5dfd14>:
   1805e0d14:	48 89 70 20          	mov    QWORD PTR [rax+0x20],rsi
   1805e0d18:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   1805e0d1f:	00 
   1805e0d20:	48 8b 83 30 0c 00 00 	mov    rax,QWORD PTR [rbx+0xc30]
   1805e0d27:	8b 0c b8             	mov    ecx,DWORD PTR [rax+rdi*4]
   1805e0d2a:	83 f9 ff             	cmp    ecx,0xffffffff
   1805e0d2d:	74 74                	je     0x1805e0da3
   1805e0d2f:	4d 85 c9             	test   r9,r9
   1805e0d32:	74 6f                	je     0x1805e0da3
   1805e0d34:	83 f9 fe             	cmp    ecx,0xfffffffe
   1805e0d37:	74 2e                	je     0x1805e0d67
   1805e0d39:	8b c1                	mov    eax,ecx
   1805e0d3b:	25 ff 7f 00 00       	and    eax,0x7fff
   1805e0d40:	8b d0                	mov    edx,eax
   1805e0d42:	48 c1 e8 09          	shr    rax,0x9
   1805e0d46:	4d 8b 04 c1          	mov    r8,QWORD PTR [r9+rax*8]
   1805e0d4a:	4d 85 c0             	test   r8,r8
   1805e0d4d:	74 18                	je     0x1805e0d67
   1805e0d4f:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1805e0d55:	48 6b c2 70          	imul   rax,rdx,0x70
   1805e0d59:	49 03 c0             	add    rax,r8
   1805e0d5c:	74 09                	je     0x1805e0d67
   1805e0d5e:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1805e0d61:	49 0f 45 c6          	cmovne rax,r14
   1805e0d65:	eb 03                	jmp    0x1805e0d6a
   1805e0d67:	49 8b c6             	mov    rax,r14
   1805e0d6a:	48 85 c0             	test   rax,rax
   1805e0d6d:	74 34                	je     0x1805e0da3
   1805e0d6f:	48 8b 30             	mov    rsi,QWORD PTR [rax]
   1805e0d72:	48 85 f6             	test   rsi,rsi
   1805e0d75:	74 2c                	je     0x1805e0da3
   1805e0d77:	48 8b d6             	mov    rdx,rsi
   1805e0d7a:	48 8d 8c 24 b0 00 00 	lea    rcx,[rsp+0xb0]
   1805e0d81:	00 
   1805e0d82:	e8 89 78 82 00       	call   0x180e08610
   1805e0d87:	48 8b ce             	mov    rcx,rsi
   1805e0d8a:	e8 61 92 02 00       	call   0x180609ff0
   1805e0d8f:	48 8d 8c 24 b0 00 00 	lea    rcx,[rsp+0xb0]
   1805e0d96:	00 
   1805e0d97:	e8 54 83 82 00       	call   0x180e090f0
   1805e0d9c:	4c 8b 0d ad b1 3e 03 	mov    r9,QWORD PTR [rip+0x33eb1ad]        # 0x1839cbf50
   1805e0da3:	48 ff c7             	inc    rdi
   1805e0da6:	48 3b fd             	cmp    rdi,rbp
   1805e0da9:	0f 8c 71 ff ff ff    	jl     0x1805e0d20
   1805e0daf:	48 8b b4 24 c8 00 00 	mov    rsi,QWORD PTR [rsp+0xc8]
   1805e0db6:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0db7 <.text+0x5dfdb7>:
   1805e0db7:	48 8b cb             	mov    rcx,rbx
   1805e0dba:	e8 31 92 02 00       	call   0x180609ff0
   1805e0dbf:	45 8b c6             	mov    r8d,r14d
   1805e0dc2:	48 8d 94 24 b0 00 00 	lea    rdx,[rsp+0xb0]
   1805e0dc9:	00 
   1805e0dca:	48 8b cb             	mov    rcx,rbx
   1805e0dcd:	e8 1e e8 83 00       	call   0x180e1f5f0
   1805e0dd2:	4c 8b b4 24 90 00 00 	mov    r14,QWORD PTR [rsp+0x90]
   1805e0dd9:	00 
   1805e0dda:	48 8b ac 24 c0 00 00 	mov    rbp,QWORD PTR [rsp+0xc0]
   1805e0de1:	00 
   1805e0de2:	83 38 ff             	cmp    DWORD PTR [rax],0xffffffff
   1805e0de5:	0f 85 84 01 00 00    	jne    0x1805e0f6f

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0deb <.text+0x5dfdeb>:
   1805e0deb:	8b 8b fc 10 00 00    	mov    ecx,DWORD PTR [rbx+0x10fc]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0df1 <.text+0x5dfdf1>:
   1805e0df1:	0f 29 b4 24 80 00 00 	movaps XMMWORD PTR [rsp+0x80],xmm6
   1805e0df8:	00 
   1805e0df9:	85 c9                	test   ecx,ecx
   1805e0dfb:	74 2a                	je     0x1805e0e27
   1805e0dfd:	83 e9 01             	sub    ecx,0x1
   1805e0e00:	74 1c                	je     0x1805e0e1e
   1805e0e02:	83 e9 01             	sub    ecx,0x1
   1805e0e05:	74 0e                	je     0x1805e0e15
   1805e0e07:	83 f9 01             	cmp    ecx,0x1
   1805e0e0a:	75 1b                	jne    0x1805e0e27
   1805e0e0c:	48 8d 0d cd 99 5e 03 	lea    rcx,[rip+0x35e99cd]        # 0x183bca7e0
   1805e0e13:	eb 19                	jmp    0x1805e0e2e
   1805e0e15:	48 8d 0d b4 99 5e 03 	lea    rcx,[rip+0x35e99b4]        # 0x183bca7d0
   1805e0e1c:	eb 10                	jmp    0x1805e0e2e
   1805e0e1e:	48 8d 0d 9b 99 5e 03 	lea    rcx,[rip+0x35e999b]        # 0x183bca7c0
   1805e0e25:	eb 07                	jmp    0x1805e0e2e
   1805e0e27:	48 8d 0d 82 99 5e 03 	lea    rcx,[rip+0x35e9982]        # 0x183bca7b0
   1805e0e2e:	e8 dd aa c8 ff       	call   0x18026b910
   1805e0e33:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1805e0e36:	48 8b cb             	mov    rcx,rbx
   1805e0e39:	0f 28 f0             	movaps xmm6,xmm0
   1805e0e3c:	ff 90 d0 0b 00 00    	call   QWORD PTR [rax+0xbd0]
   1805e0e42:	84 c0                	test   al,al
   1805e0e44:	74 1a                	je     0x1805e0e60
   1805e0e46:	f3 0f 10 0d 86 5d 52 	movss  xmm1,DWORD PTR [rip+0x2525d86]        # 0x182b06bd4
   1805e0e4d:	02 
   1805e0e4e:	f3 0f 10 05 f6 64 3f 	movss  xmm0,DWORD PTR [rip+0x23f64f6]        # 0x1829d734c
   1805e0e55:	02 
   1805e0e56:	ff 15 d4 23 3c 02    	call   QWORD PTR [rip+0x23c23d4]        # 0x1829a3230
   1805e0e5c:	f3 0f 59 f0          	mulss  xmm6,xmm0
   1805e0e60:	48 8b 05 21 99 5e 03 	mov    rax,QWORD PTR [rip+0x35e9921]        # 0x183bca788
   1805e0e67:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1805e0e6b:	0f 84 bd 00 00 00    	je     0x1805e0f2e
   1805e0e71:	48 8b cb             	mov    rcx,rbx

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0e74 <.text+0x5dfe74>:
   1805e0e74:	0f 29 7c 24 70       	movaps XMMWORD PTR [rsp+0x70],xmm7
   1805e0e79:	e8 12 bd 83 00       	call   0x180e1cb90
   1805e0e7e:	48 8b 13             	mov    rdx,QWORD PTR [rbx]
   1805e0e81:	48 8b cb             	mov    rcx,rbx
   1805e0e84:	48 8b f8             	mov    rdi,rax
   1805e0e87:	ff 92 d0 0b 00 00    	call   QWORD PTR [rdx+0xbd0]
   1805e0e8d:	0f 57 ff             	xorps  xmm7,xmm7
   1805e0e90:	84 c0                	test   al,al
   1805e0e92:	74 05                	je     0x1805e0e99
   1805e0e94:	0f 57 d2             	xorps  xmm2,xmm2
   1805e0e97:	eb 08                	jmp    0x1805e0ea1
   1805e0e99:	f3 0f 10 15 9f d2 4d 	movss  xmm2,DWORD PTR [rip+0x24dd29f]        # 0x182abe140
   1805e0ea0:	02 
   1805e0ea1:	f3 0f 10 4f 04       	movss  xmm1,DWORD PTR [rdi+0x4]
   1805e0ea6:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   1805e0eab:	f3 0f 10 07          	movss  xmm0,DWORD PTR [rdi]
   1805e0eaf:	f3 0f 58 cf          	addss  xmm1,xmm7
   1805e0eb3:	f3 0f 58 57 08       	addss  xmm2,DWORD PTR [rdi+0x8]
   1805e0eb8:	f3 0f 58 c7          	addss  xmm0,xmm7
   1805e0ebc:	f3 0f 11 4c 24 34    	movss  DWORD PTR [rsp+0x34],xmm1
   1805e0ec2:	f3 0f 11 54 24 38    	movss  DWORD PTR [rsp+0x38],xmm2
   1805e0ec8:	f3 0f 11 44 24 30    	movss  DWORD PTR [rsp+0x30],xmm0
   1805e0ece:	e8 2d 2a 70 01       	call   0x181ce3900
   1805e0ed3:	48 8d 05 9e 8c 3e 02 	lea    rax,[rip+0x23e8c9e]        # 0x1829c9b78
   1805e0eda:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   1805e0edf:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   1805e0ee4:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   1805e0ee9:	e8 a2 40 70 01       	call   0x181ce4f90
   1805e0eee:	48 8d 44 24 40       	lea    rax,[rsp+0x40]
   1805e0ef3:	48 c7 44 24 40 00 00 	mov    QWORD PTR [rsp+0x40],0x0
   1805e0efa:	00 00 
   1805e0efc:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   1805e0f01:	4c 8d 44 24 30       	lea    r8,[rsp+0x30]
   1805e0f06:	41 b9 01 00 00 00    	mov    r9d,0x1
   1805e0f0c:	c7 44 24 20 01 00 00 	mov    DWORD PTR [rsp+0x20],0x1
   1805e0f13:	00 
   1805e0f14:	0f 57 c9             	xorps  xmm1,xmm1
   1805e0f17:	c7 44 24 48 00 00 00 	mov    DWORD PTR [rsp+0x48],0x0
   1805e0f1e:	00 
   1805e0f1f:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   1805e0f24:	e8 27 cf c0 01       	call   0x1821ede50
   1805e0f29:	0f 28 7c 24 70       	movaps xmm7,XMMWORD PTR [rsp+0x70]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0f2e <.text+0x5dff2e>:
   1805e0f2e:	48 8b 53 10          	mov    rdx,QWORD PTR [rbx+0x10]
   1805e0f32:	48 8d 8c 24 b0 00 00 	lea    rcx,[rsp+0xb0]
   1805e0f39:	00 
   1805e0f3a:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1805e0f3d:	e8 de d3 42 00       	call   0x180a0e320
   1805e0f42:	0f 28 d6             	movaps xmm2,xmm6
   1805e0f45:	48 8d 94 24 b0 00 00 	lea    rdx,[rsp+0xb0]
   1805e0f4c:	00 
   1805e0f4d:	48 8d 8c 24 b8 00 00 	lea    rcx,[rsp+0xb8]
   1805e0f54:	00 
   1805e0f55:	e8 26 11 c7 ff       	call   0x180252080
   1805e0f5a:	45 33 c0             	xor    r8d,r8d
   1805e0f5d:	48 8b cb             	mov    rcx,rbx
   1805e0f60:	8b 10                	mov    edx,DWORD PTR [rax]
   1805e0f62:	e8 29 09 85 00       	call   0x180e31890
   1805e0f67:	0f 28 b4 24 80 00 00 	movaps xmm6,XMMWORD PTR [rsp+0x80]
   1805e0f6e:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0f6f <.text+0x5dff6f>:
   1805e0f6f:	48 81 c4 98 00 00 00 	add    rsp,0x98
   1805e0f76:	5f                   	pop    rdi
   1805e0f77:	5b                   	pop    rbx
   1805e0f78:	c3                   	ret
