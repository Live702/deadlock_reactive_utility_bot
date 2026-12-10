
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e1970 <.text+0x5e0970>:
   1805e1970:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   1805e1975:	55                   	push   rbp
   1805e1976:	56                   	push   rsi
   1805e1977:	57                   	push   rdi
   1805e1978:	41 54                	push   r12
   1805e197a:	41 55                	push   r13
   1805e197c:	41 56                	push   r14
   1805e197e:	41 57                	push   r15
   1805e1980:	48 8d 6c 24 d9       	lea    rbp,[rsp-0x27]
   1805e1985:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
   1805e198c:	0f b6 da             	movzx  ebx,dl
   1805e198f:	48 8b f9             	mov    rdi,rcx
   1805e1992:	48 8d 15 ef 30 52 02 	lea    rdx,[rip+0x25230ef]        # 0x182b04a88
   1805e1999:	e8 b2 09 04 00       	call   0x180622350
   1805e199e:	48 8b 8f 40 0d 00 00 	mov    rcx,QWORD PTR [rdi+0xd40]
   1805e19a5:	45 33 ed             	xor    r13d,r13d
   1805e19a8:	48 85 c9             	test   rcx,rcx
   1805e19ab:	0f 84 a3 00 00 00    	je     0x1805e1a54
   1805e19b1:	8b 49 48             	mov    ecx,DWORD PTR [rcx+0x48]
   1805e19b4:	83 f9 ff             	cmp    ecx,0xffffffff
   1805e19b7:	74 4c                	je     0x1805e1a05
   1805e19b9:	4c 8b 05 90 a5 3e 03 	mov    r8,QWORD PTR [rip+0x33ea590]        # 0x1839cbf50
   1805e19c0:	4d 85 c0             	test   r8,r8
   1805e19c3:	74 40                	je     0x1805e1a05
   1805e19c5:	83 f9 fe             	cmp    ecx,0xfffffffe
   1805e19c8:	74 2e                	je     0x1805e19f8
   1805e19ca:	8b c1                	mov    eax,ecx
   1805e19cc:	25 ff 7f 00 00       	and    eax,0x7fff
   1805e19d1:	8b d0                	mov    edx,eax
   1805e19d3:	48 c1 e8 09          	shr    rax,0x9
   1805e19d7:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   1805e19db:	4d 85 c9             	test   r9,r9
   1805e19de:	74 18                	je     0x1805e19f8
   1805e19e0:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1805e19e6:	48 6b c2 70          	imul   rax,rdx,0x70
   1805e19ea:	49 03 c1             	add    rax,r9
   1805e19ed:	74 09                	je     0x1805e19f8
   1805e19ef:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1805e19f2:	49 0f 45 c5          	cmovne rax,r13
   1805e19f6:	eb 03                	jmp    0x1805e19fb
   1805e19f8:	49 8b c5             	mov    rax,r13
   1805e19fb:	48 85 c0             	test   rax,rax
   1805e19fe:	74 05                	je     0x1805e1a05
   1805e1a00:	4c 8b 38             	mov    r15,QWORD PTR [rax]
   1805e1a03:	eb 03                	jmp    0x1805e1a08
   1805e1a05:	4d 8b fd             	mov    r15,r13
   1805e1a08:	4c 89 7d a7          	mov    QWORD PTR [rbp-0x59],r15
   1805e1a0c:	4d 85 ff             	test   r15,r15
   1805e1a0f:	74 4a                	je     0x1805e1a5b
   1805e1a11:	49 8b cf             	mov    rcx,r15
   1805e1a14:	e8 57 64 84 00       	call   0x180e27e70
   1805e1a19:	8b 97 10 0f 00 00    	mov    edx,DWORD PTR [rdi+0xf10]
   1805e1a1f:	49 8b f7             	mov    rsi,r15
   1805e1a22:	8b ca                	mov    ecx,edx
   1805e1a24:	4c 89 7d a7          	mov    QWORD PTR [rbp-0x59],r15
   1805e1a28:	c1 ea 10             	shr    edx,0x10
   1805e1a2b:	81 e1 00 80 01 00    	and    ecx,0x18000
   1805e1a31:	80 e2 01             	and    dl,0x1
   1805e1a34:	89 4d 77             	mov    DWORD PTR [rbp+0x77],ecx
   1805e1a37:	89 55 7f             	mov    DWORD PTR [rbp+0x7f],edx
   1805e1a3a:	48 85 c0             	test   rax,rax
   1805e1a3d:	74 39                	je     0x1805e1a78
   1805e1a3f:	83 b8 40 0c 00 00 06 	cmp    DWORD PTR [rax+0xc40],0x6
   1805e1a46:	4c 89 7d a7          	mov    QWORD PTR [rbp-0x59],r15
   1805e1a4a:	75 2c                	jne    0x1805e1a78
   1805e1a4c:	b0 01                	mov    al,0x1
   1805e1a4e:	4c 89 7d a7          	mov    QWORD PTR [rbp-0x59],r15
   1805e1a52:	eb 26                	jmp    0x1805e1a7a
   1805e1a54:	4c 89 6d a7          	mov    QWORD PTR [rbp-0x59],r13
   1805e1a58:	4d 8b fd             	mov    r15,r13
   1805e1a5b:	8b 87 10 0f 00 00    	mov    eax,DWORD PTR [rdi+0xf10]
   1805e1a61:	8b c8                	mov    ecx,eax
   1805e1a63:	48 8b 75 a7          	mov    rsi,QWORD PTR [rbp-0x59]
   1805e1a67:	81 e1 00 80 01 00    	and    ecx,0x18000
   1805e1a6d:	c1 e8 10             	shr    eax,0x10
   1805e1a70:	24 01                	and    al,0x1
   1805e1a72:	89 4d 77             	mov    DWORD PTR [rbp+0x77],ecx
   1805e1a75:	88 45 7f             	mov    BYTE PTR [rbp+0x7f],al
   1805e1a78:	32 c0                	xor    al,al
   1805e1a7a:	85 c9                	test   ecx,ecx
   1805e1a7c:	74 0f                	je     0x1805e1a8d
   1805e1a7e:	48 85 f6             	test   rsi,rsi
   1805e1a81:	74 04                	je     0x1805e1a87
   1805e1a83:	84 c0                	test   al,al
   1805e1a85:	74 06                	je     0x1805e1a8d
   1805e1a87:	c6 45 67 01          	mov    BYTE PTR [rbp+0x67],0x1
   1805e1a8b:	eb 04                	jmp    0x1805e1a91
   1805e1a8d:	c6 45 67 00          	mov    BYTE PTR [rbp+0x67],0x0
   1805e1a91:	80 bf 69 0f 00 00 00 	cmp    BYTE PTR [rdi+0xf69],0x0
   1805e1a98:	48 8d 05 31 28 52 02 	lea    rax,[rip+0x2522831]        # 0x182b042d0
   1805e1a9f:	48 8d 0d fa 2f 52 02 	lea    rcx,[rip+0x2522ffa]        # 0x182b04aa0
   1805e1aa6:	74 44                	je     0x1805e1aec
   1805e1aa8:	48 85 f6             	test   rsi,rsi
   1805e1aab:	75 38                	jne    0x1805e1ae5
   1805e1aad:	8b 15 dd 91 5e 03    	mov    edx,DWORD PTR [rip+0x35e91dd]        # 0x183bcac90
   1805e1ab3:	4c 8d 45 f7          	lea    r8,[rbp-0x9]
   1805e1ab7:	48 89 45 af          	mov    QWORD PTR [rbp-0x51],rax
   1805e1abb:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1805e1abe:	48 89 4d bf          	mov    QWORD PTR [rbp-0x41],rcx
   1805e1ac2:	48 8b cf             	mov    rcx,rdi
   1805e1ac5:	f2 0f 10 4d bf       	movsd  xmm1,QWORD PTR [rbp-0x41]
   1805e1aca:	48 c7 45 b7 d0 14 00 	mov    QWORD PTR [rbp-0x49],0x14d0
   1805e1ad1:	00 
   1805e1ad2:	0f 10 45 af          	movups xmm0,XMMWORD PTR [rbp-0x51]
   1805e1ad6:	f2 0f 11 4d 07       	movsd  QWORD PTR [rbp+0x7],xmm1
   1805e1adb:	0f 29 45 f7          	movaps XMMWORD PTR [rbp-0x9],xmm0
   1805e1adf:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1805e1ae5:	c6 87 69 0f 00 00 00 	mov    BYTE PTR [rdi+0xf69],0x0
   1805e1aec:	8b 05 92 91 5e 03    	mov    eax,DWORD PTR [rip+0x35e9192]        # 0x183bcac84
   1805e1af2:	4c 8d 45 c7          	lea    r8,[rbp-0x39]
   1805e1af6:	0f 57 c0             	xorps  xmm0,xmm0
   1805e1af9:	89 45 c7             	mov    DWORD PTR [rbp-0x39],eax
   1805e1afc:	8b 05 72 91 5e 03    	mov    eax,DWORD PTR [rip+0x35e9172]        # 0x183bcac74
   1805e1b02:	41 be 01 00 00 00    	mov    r14d,0x1
   1805e1b08:	89 45 cb             	mov    DWORD PTR [rbp-0x35],eax
   1805e1b0b:	0f 11 45 cf          	movups XMMWORD PTR [rbp-0x31],xmm0
   1805e1b0f:	66 44 89 6d ef       	mov    WORD PTR [rbp-0x11],r13w
   1805e1b14:	0f 11 45 df          	movups XMMWORD PTR [rbp-0x21],xmm0
   1805e1b18:	41 8b 00             	mov    eax,DWORD PTR [r8]
   1805e1b1b:	83 f8 ff             	cmp    eax,0xffffffff
   1805e1b1e:	74 23                	je     0x1805e1b43
   1805e1b20:	3b 05 32 91 5e 03    	cmp    eax,DWORD PTR [rip+0x35e9132]        # 0x183bcac58
   1805e1b26:	74 1b                	je     0x1805e1b43
   1805e1b28:	0f b7 c8             	movzx  ecx,ax
   1805e1b2b:	48 8d 55 cf          	lea    rdx,[rbp-0x31]
   1805e1b2f:	8b c1                	mov    eax,ecx
   1805e1b31:	83 e1 1f             	and    ecx,0x1f
   1805e1b34:	48 c1 e8 05          	shr    rax,0x5
   1805e1b38:	48 8d 14 82          	lea    rdx,[rdx+rax*4]
   1805e1b3c:	41 8b c6             	mov    eax,r14d
   1805e1b3f:	d3 e0                	shl    eax,cl
   1805e1b41:	09 02                	or     DWORD PTR [rdx],eax
   1805e1b43:	49 83 c0 04          	add    r8,0x4
   1805e1b47:	48 8d 45 cf          	lea    rax,[rbp-0x31]
   1805e1b4b:	4c 3b c0             	cmp    r8,rax
   1805e1b4e:	75 c8                	jne    0x1805e1b18
   1805e1b50:	80 bf 62 0e 00 00 00 	cmp    BYTE PTR [rdi+0xe62],0x0
   1805e1b57:	45 8b e6             	mov    r12d,r14d
   1805e1b5a:	0f 85 e8 00 00 00    	jne    0x1805e1c48
   1805e1b60:	48 83 bf 68 0e 00 00 	cmp    QWORD PTR [rdi+0xe68],0x0
   1805e1b67:	00 
   1805e1b68:	0f 84 da 00 00 00    	je     0x1805e1c48
   1805e1b6e:	48 8d 8f 08 0e 00 00 	lea    rcx,[rdi+0xe08]
   1805e1b75:	e8 96 e1 10 00       	call   0x1806efd10
   1805e1b7a:	84 c0                	test   al,al
   1805e1b7c:	0f 85 c6 00 00 00    	jne    0x1805e1c48
   1805e1b82:	8b 15 fc 90 5e 03    	mov    edx,DWORD PTR [rip+0x35e90fc]        # 0x183bcac84
   1805e1b88:	48 8b 8f 68 0e 00 00 	mov    rcx,QWORD PTR [rdi+0xe68]
   1805e1b8f:	e8 dc 2c 01 00       	call   0x1805f4870
   1805e1b94:	84 c0                	test   al,al
   1805e1b96:	75 42                	jne    0x1805e1bda
   1805e1b98:	8b 15 e6 90 5e 03    	mov    edx,DWORD PTR [rip+0x35e90e6]        # 0x183bcac84
   1805e1b9e:	48 8b cf             	mov    rcx,rdi
   1805e1ba1:	e8 6a 65 01 00       	call   0x1805f8110
   1805e1ba6:	84 c0                	test   al,al
   1805e1ba8:	75 30                	jne    0x1805e1bda
   1805e1baa:	8b 05 d4 90 5e 03    	mov    eax,DWORD PTR [rip+0x35e90d4]        # 0x183bcac84
   1805e1bb0:	83 f8 ff             	cmp    eax,0xffffffff
   1805e1bb3:	74 25                	je     0x1805e1bda
   1805e1bb5:	3b 05 9d 90 5e 03    	cmp    eax,DWORD PTR [rip+0x35e909d]        # 0x183bcac58
   1805e1bbb:	74 1d                	je     0x1805e1bda
   1805e1bbd:	0f b7 c8             	movzx  ecx,ax
   1805e1bc0:	48 8d 55 cf          	lea    rdx,[rbp-0x31]
   1805e1bc4:	8b c1                	mov    eax,ecx
   1805e1bc6:	83 e1 1f             	and    ecx,0x1f
   1805e1bc9:	48 c1 e8 05          	shr    rax,0x5
   1805e1bcd:	48 8d 14 82          	lea    rdx,[rdx+rax*4]
   1805e1bd1:	41 8b c6             	mov    eax,r14d
   1805e1bd4:	d3 e0                	shl    eax,cl
   1805e1bd6:	f7 d0                	not    eax
   1805e1bd8:	21 02                	and    DWORD PTR [rdx],eax
   1805e1bda:	8b 15 94 90 5e 03    	mov    edx,DWORD PTR [rip+0x35e9094]        # 0x183bcac74
   1805e1be0:	48 8b 8f 68 0e 00 00 	mov    rcx,QWORD PTR [rdi+0xe68]
   1805e1be7:	e8 84 2c 01 00       	call   0x1805f4870
   1805e1bec:	84 c0                	test   al,al
   1805e1bee:	75 42                	jne    0x1805e1c32
   1805e1bf0:	8b 15 7e 90 5e 03    	mov    edx,DWORD PTR [rip+0x35e907e]        # 0x183bcac74
   1805e1bf6:	48 8b cf             	mov    rcx,rdi
   1805e1bf9:	e8 12 65 01 00       	call   0x1805f8110
   1805e1bfe:	84 c0                	test   al,al
   1805e1c00:	75 30                	jne    0x1805e1c32
   1805e1c02:	8b 05 6c 90 5e 03    	mov    eax,DWORD PTR [rip+0x35e906c]        # 0x183bcac74
   1805e1c08:	83 f8 ff             	cmp    eax,0xffffffff
   1805e1c0b:	74 25                	je     0x1805e1c32
   1805e1c0d:	3b 05 45 90 5e 03    	cmp    eax,DWORD PTR [rip+0x35e9045]        # 0x183bcac58
   1805e1c13:	74 1d                	je     0x1805e1c32
   1805e1c15:	0f b7 c8             	movzx  ecx,ax
   1805e1c18:	48 8d 55 cf          	lea    rdx,[rbp-0x31]
   1805e1c1c:	8b c1                	mov    eax,ecx
   1805e1c1e:	83 e1 1f             	and    ecx,0x1f
   1805e1c21:	48 c1 e8 05          	shr    rax,0x5
   1805e1c25:	48 8d 14 82          	lea    rdx,[rdx+rax*4]
   1805e1c29:	41 8b c6             	mov    eax,r14d
   1805e1c2c:	d3 e0                	shl    eax,cl
   1805e1c2e:	f7 d0                	not    eax
   1805e1c30:	21 02                	and    DWORD PTR [rdx],eax
   1805e1c32:	48 8b 87 68 0e 00 00 	mov    rax,QWORD PTR [rdi+0xe68]
   1805e1c39:	f7 40 14 00 02 00 00 	test   DWORD PTR [rax+0x14],0x200
   1805e1c40:	75 06                	jne    0x1805e1c48
   1805e1c42:	84 db                	test   bl,bl
   1805e1c44:	45 0f 44 e5          	cmove  r12d,r13d
   1805e1c48:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1805e1c4b:	48 8d 55 cf          	lea    rdx,[rbp-0x31]
   1805e1c4f:	48 8b cf             	mov    rcx,rdi
   1805e1c52:	ff 90 48 0d 00 00    	call   QWORD PTR [rax+0xd48]
   1805e1c58:	80 7d 67 00          	cmp    BYTE PTR [rbp+0x67],0x0
   1805e1c5c:	41 be ff ff 00 00    	mov    r14d,0xffff
   1805e1c62:	8b 1d 1c 90 5e 03    	mov    ebx,DWORD PTR [rip+0x35e901c]        # 0x183bcac84
   1805e1c68:	0f 85 0d 01 00 00    	jne    0x1805e1d7b
   1805e1c6e:	83 fb ff             	cmp    ebx,0xffffffff
   1805e1c71:	74 73                	je     0x1805e1ce6
   1805e1c73:	3b 1d df 8f 5e 03    	cmp    ebx,DWORD PTR [rip+0x35e8fdf]        # 0x183bcac58
   1805e1c79:	74 6b                	je     0x1805e1ce6
   1805e1c7b:	0f b7 35 04 90 5e 03 	movzx  esi,WORD PTR [rip+0x35e9004]        # 0x183bcac86
   1805e1c82:	e8 d9 13 00 00       	call   0x1805e3060
   1805e1c87:	48 8b d0             	mov    rdx,rax
   1805e1c8a:	0f b7 45 ef          	movzx  eax,WORD PTR [rbp-0x11]
   1805e1c8e:	66 41 3b c6          	cmp    ax,r14w
   1805e1c92:	74 4e                	je     0x1805e1ce2
   1805e1c94:	66 41 3b f6          	cmp    si,r14w
   1805e1c98:	74 48                	je     0x1805e1ce2
   1805e1c9a:	66 3b c6             	cmp    ax,si
   1805e1c9d:	74 28                	je     0x1805e1cc7
   1805e1c9f:	66 85 c0             	test   ax,ax
   1805e1ca2:	74 23                	je     0x1805e1cc7
   1805e1ca4:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
   1805e1ca8:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   1805e1caf:	00 
   1805e1cb0:	0f b7 c8             	movzx  ecx,ax
   1805e1cb3:	48 8b 04 ca          	mov    rax,QWORD PTR [rdx+rcx*8]
   1805e1cb7:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
   1805e1cbb:	66 3b c6             	cmp    ax,si
   1805e1cbe:	74 07                	je     0x1805e1cc7
   1805e1cc0:	66 85 c0             	test   ax,ax
   1805e1cc3:	75 eb                	jne    0x1805e1cb0
   1805e1cc5:	eb 1b                	jmp    0x1805e1ce2
   1805e1cc7:	0f b7 c3             	movzx  eax,bx
   1805e1cca:	8b d0                	mov    edx,eax
   1805e1ccc:	83 e0 1f             	and    eax,0x1f
   1805e1ccf:	48 c1 ea 05          	shr    rdx,0x5
   1805e1cd3:	8b c8                	mov    ecx,eax
   1805e1cd5:	8b 44 95 cf          	mov    eax,DWORD PTR [rbp+rdx*4-0x31]
   1805e1cd9:	0f a3 c8             	bt     eax,ecx
   1805e1cdc:	0f 82 bb 01 00 00    	jb     0x1805e1e9d
   1805e1ce2:	48 8b 75 a7          	mov    rsi,QWORD PTR [rbp-0x59]
   1805e1ce6:	8b 05 88 8f 5e 03    	mov    eax,DWORD PTR [rip+0x35e8f88]        # 0x183bcac74
   1805e1cec:	83 f8 ff             	cmp    eax,0xffffffff
   1805e1cef:	74 54                	je     0x1805e1d45
   1805e1cf1:	3b 05 61 8f 5e 03    	cmp    eax,DWORD PTR [rip+0x35e8f61]        # 0x183bcac58
   1805e1cf7:	74 4c                	je     0x1805e1d45
   1805e1cf9:	0f b7 1d 76 8f 5e 03 	movzx  ebx,WORD PTR [rip+0x35e8f76]        # 0x183bcac76
   1805e1d00:	e8 5b 13 00 00       	call   0x1805e3060
   1805e1d05:	48 8b d0             	mov    rdx,rax
   1805e1d08:	0f b7 45 ef          	movzx  eax,WORD PTR [rbp-0x11]
   1805e1d0c:	66 41 3b c6          	cmp    ax,r14w
   1805e1d10:	74 33                	je     0x1805e1d45
   1805e1d12:	66 41 3b de          	cmp    bx,r14w
   1805e1d16:	74 2d                	je     0x1805e1d45
   1805e1d18:	66 3b c3             	cmp    ax,bx
   1805e1d1b:	74 28                	je     0x1805e1d45
   1805e1d1d:	66 85 c0             	test   ax,ax
   1805e1d20:	74 23                	je     0x1805e1d45
   1805e1d22:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
   1805e1d26:	66 66 0f 1f 84 00 00 	data16 nop WORD PTR [rax+rax*1+0x0]
   1805e1d2d:	00 00 00 
   1805e1d30:	0f b7 c8             	movzx  ecx,ax
   1805e1d33:	48 8b 04 ca          	mov    rax,QWORD PTR [rdx+rcx*8]
   1805e1d37:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
   1805e1d3b:	66 3b c3             	cmp    ax,bx
   1805e1d3e:	74 05                	je     0x1805e1d45
   1805e1d40:	66 85 c0             	test   ax,ax
   1805e1d43:	75 eb                	jne    0x1805e1d30
   1805e1d45:	45 84 e4             	test   r12b,r12b
   1805e1d48:	0f 85 4f 01 00 00    	jne    0x1805e1e9d
   1805e1d4e:	48 8d 15 5b 2d 52 02 	lea    rdx,[rip+0x2522d5b]        # 0x182b04ab0
   1805e1d55:	c6 87 48 0d 00 00 01 	mov    BYTE PTR [rdi+0xd48],0x1
   1805e1d5c:	48 8b cf             	mov    rcx,rdi
   1805e1d5f:	e8 ec 05 04 00       	call   0x180622350
   1805e1d64:	48 8d 15 0d fc 51 02 	lea    rdx,[rip+0x251fc0d]        # 0x182b01978
   1805e1d6b:	48 8b cf             	mov    rcx,rdi
   1805e1d6e:	e8 dd 05 04 00       	call   0x180622350
   1805e1d73:	48 85 f6             	test   rsi,rsi
   1805e1d76:	e9 c0 04 00 00       	jmp    0x1805e223b
   1805e1d7b:	83 fb ff             	cmp    ebx,0xffffffff
   1805e1d7e:	74 72                	je     0x1805e1df2
   1805e1d80:	3b 1d d2 8e 5e 03    	cmp    ebx,DWORD PTR [rip+0x35e8ed2]        # 0x183bcac58
   1805e1d86:	74 6a                	je     0x1805e1df2
   1805e1d88:	0f b7 35 f7 8e 5e 03 	movzx  esi,WORD PTR [rip+0x35e8ef7]        # 0x183bcac86
   1805e1d8f:	e8 cc 12 00 00       	call   0x1805e3060
   1805e1d94:	48 8b d0             	mov    rdx,rax
   1805e1d97:	0f b7 45 ef          	movzx  eax,WORD PTR [rbp-0x11]
   1805e1d9b:	66 41 3b c6          	cmp    ax,r14w
   1805e1d9f:	74 51                	je     0x1805e1df2
   1805e1da1:	66 41 3b f6          	cmp    si,r14w
   1805e1da5:	74 4b                	je     0x1805e1df2
   1805e1da7:	66 3b c6             	cmp    ax,si
   1805e1daa:	74 2b                	je     0x1805e1dd7
   1805e1dac:	66 85 c0             	test   ax,ax
   1805e1daf:	74 26                	je     0x1805e1dd7
   1805e1db1:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
   1805e1db5:	66 66 66 0f 1f 84 00 	data16 data16 nop WORD PTR [rax+rax*1+0x0]
   1805e1dbc:	00 00 00 00 
   1805e1dc0:	0f b7 c8             	movzx  ecx,ax
   1805e1dc3:	48 8b 04 ca          	mov    rax,QWORD PTR [rdx+rcx*8]
   1805e1dc7:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
   1805e1dcb:	66 3b c6             	cmp    ax,si
   1805e1dce:	74 07                	je     0x1805e1dd7
   1805e1dd0:	66 85 c0             	test   ax,ax
   1805e1dd3:	75 eb                	jne    0x1805e1dc0
   1805e1dd5:	eb 1b                	jmp    0x1805e1df2
   1805e1dd7:	0f b7 c3             	movzx  eax,bx
   1805e1dda:	8b d0                	mov    edx,eax
   1805e1ddc:	83 e0 1f             	and    eax,0x1f
   1805e1ddf:	48 c1 ea 05          	shr    rdx,0x5
   1805e1de3:	8b c8                	mov    ecx,eax
   1805e1de5:	8b 44 95 cf          	mov    eax,DWORD PTR [rbp+rdx*4-0x31]
   1805e1de9:	0f a3 c8             	bt     eax,ecx
   1805e1dec:	0f 82 ab 00 00 00    	jb     0x1805e1e9d
   1805e1df2:	8b 1d 7c 8e 5e 03    	mov    ebx,DWORD PTR [rip+0x35e8e7c]        # 0x183bcac74
   1805e1df8:	83 fb ff             	cmp    ebx,0xffffffff
   1805e1dfb:	74 71                	je     0x1805e1e6e
   1805e1dfd:	3b 1d 55 8e 5e 03    	cmp    ebx,DWORD PTR [rip+0x35e8e55]        # 0x183bcac58
   1805e1e03:	74 69                	je     0x1805e1e6e
   1805e1e05:	0f b7 35 6a 8e 5e 03 	movzx  esi,WORD PTR [rip+0x35e8e6a]        # 0x183bcac76
   1805e1e0c:	e8 4f 12 00 00       	call   0x1805e3060
   1805e1e11:	48 8b d0             	mov    rdx,rax
   1805e1e14:	0f b7 45 ef          	movzx  eax,WORD PTR [rbp-0x11]
   1805e1e18:	66 41 3b c6          	cmp    ax,r14w
   1805e1e1c:	74 50                	je     0x1805e1e6e
   1805e1e1e:	66 41 3b f6          	cmp    si,r14w
   1805e1e22:	74 4a                	je     0x1805e1e6e
   1805e1e24:	66 3b c6             	cmp    ax,si
   1805e1e27:	74 2e                	je     0x1805e1e57
   1805e1e29:	66 85 c0             	test   ax,ax
   1805e1e2c:	74 29                	je     0x1805e1e57
   1805e1e2e:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
   1805e1e32:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   1805e1e36:	66 66 0f 1f 84 00 00 	data16 nop WORD PTR [rax+rax*1+0x0]
   1805e1e3d:	00 00 00 
   1805e1e40:	0f b7 c8             	movzx  ecx,ax
   1805e1e43:	48 8b 04 ca          	mov    rax,QWORD PTR [rdx+rcx*8]
   1805e1e47:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
   1805e1e4b:	66 3b c6             	cmp    ax,si
   1805e1e4e:	74 07                	je     0x1805e1e57
   1805e1e50:	66 85 c0             	test   ax,ax
   1805e1e53:	75 eb                	jne    0x1805e1e40
   1805e1e55:	eb 17                	jmp    0x1805e1e6e
   1805e1e57:	0f b7 c3             	movzx  eax,bx
   1805e1e5a:	8b d0                	mov    edx,eax
   1805e1e5c:	83 e0 1f             	and    eax,0x1f
   1805e1e5f:	48 c1 ea 05          	shr    rdx,0x5
   1805e1e63:	8b c8                	mov    ecx,eax
   1805e1e65:	8b 44 95 cf          	mov    eax,DWORD PTR [rbp+rdx*4-0x31]
   1805e1e69:	0f a3 c8             	bt     eax,ecx
   1805e1e6c:	72 2f                	jb     0x1805e1e9d
   1805e1e6e:	48 8b 87 68 0e 00 00 	mov    rax,QWORD PTR [rdi+0xe68]
   1805e1e75:	48 85 c0             	test   rax,rax
   1805e1e78:	74 23                	je     0x1805e1e9d
   1805e1e7a:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1805e1e7d:	4c 8d 05 22 f1 3d 02 	lea    r8,[rip+0x23df122]        # 0x1829c0fa6
   1805e1e84:	48 85 c0             	test   rax,rax
   1805e1e87:	48 8d 15 62 2c 52 02 	lea    rdx,[rip+0x2522c62]        # 0x182b04af0
   1805e1e8e:	b9 02 00 00 00       	mov    ecx,0x2
   1805e1e93:	4c 0f 45 c0          	cmovne r8,rax
   1805e1e97:	ff 15 2b 12 3c 02    	call   QWORD PTR [rip+0x23c122b]        # 0x1829a30c8
   1805e1e9d:	83 bf 40 0c 00 00 00 	cmp    DWORD PTR [rdi+0xc40],0x0
   1805e1ea4:	c6 87 48 0d 00 00 00 	mov    BYTE PTR [rdi+0xd48],0x0
   1805e1eab:	0f 84 61 01 00 00    	je     0x1805e2012
   1805e1eb1:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1805e1eb4:	48 8b cf             	mov    rcx,rdi
   1805e1eb7:	ff 90 b8 0d 00 00    	call   QWORD PTR [rax+0xdb8]
   1805e1ebd:	84 c0                	test   al,al
   1805e1ebf:	0f 84 4d 01 00 00    	je     0x1805e2012
   1805e1ec5:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1805e1ec8:	48 8b cf             	mov    rcx,rdi
   1805e1ecb:	ff 90 c0 0d 00 00    	call   QWORD PTR [rax+0xdc0]
   1805e1ed1:	48 8b 8f 40 0d 00 00 	mov    rcx,QWORD PTR [rdi+0xd40]
   1805e1ed8:	4c 8b f8             	mov    r15,rax
   1805e1edb:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   1805e1ede:	ff 92 f0 00 00 00    	call   QWORD PTR [rdx+0xf0]
   1805e1ee4:	4c 8b 75 a7          	mov    r14,QWORD PTR [rbp-0x59]
   1805e1ee8:	4d 3b fe             	cmp    r15,r14
   1805e1eeb:	0f 84 25 01 00 00    	je     0x1805e2016
   1805e1ef1:	8b b7 50 0f 00 00    	mov    esi,DWORD PTR [rdi+0xf50]
   1805e1ef7:	4c 89 7d 1f          	mov    QWORD PTR [rbp+0x1f],r15
   1805e1efb:	0f 1f 44 00 00       	nop    DWORD PTR [rax+rax*1+0x0]
   1805e1f00:	83 fe ff             	cmp    esi,0xffffffff
   1805e1f03:	0f 84 e1 00 00 00    	je     0x1805e1fea
   1805e1f09:	f7 87 44 0f 00 00 ff 	test   DWORD PTR [rdi+0xf44],0x7fffffff
   1805e1f10:	ff ff 7f 
   1805e1f13:	49 8b d5             	mov    rdx,r13
   1805e1f16:	74 07                	je     0x1805e1f1f
   1805e1f18:	48 8b 97 48 0f 00 00 	mov    rdx,QWORD PTR [rdi+0xf48]
   1805e1f1f:	48 63 c6             	movsxd rax,esi
   1805e1f22:	48 6b c8 38          	imul   rcx,rax,0x38
   1805e1f26:	8b 04 11             	mov    eax,DWORD PTR [rcx+rdx*1]
   1805e1f29:	83 f8 ff             	cmp    eax,0xffffffff
   1805e1f2c:	74 04                	je     0x1805e1f32
   1805e1f2e:	8b f0                	mov    esi,eax
   1805e1f30:	eb ce                	jmp    0x1805e1f00
   1805e1f32:	8b d6                	mov    edx,esi
   1805e1f34:	48 8d 8f 40 0f 00 00 	lea    rcx,[rdi+0xf40]
   1805e1f3b:	e8 c0 54 02 00       	call   0x180607400
   1805e1f40:	f7 87 44 0f 00 00 ff 	test   DWORD PTR [rdi+0xf44],0x7fffffff
   1805e1f47:	ff ff 7f 
   1805e1f4a:	44 8b f8             	mov    r15d,eax
   1805e1f4d:	49 8b cd             	mov    rcx,r13
   1805e1f50:	74 07                	je     0x1805e1f59
   1805e1f52:	48 8b 8f 48 0f 00 00 	mov    rcx,QWORD PTR [rdi+0xf48]
   1805e1f59:	48 63 c6             	movsxd rax,esi
   1805e1f5c:	48 6b d8 38          	imul   rbx,rax,0x38
   1805e1f60:	48 8b 5c 0b 10       	mov    rbx,QWORD PTR [rbx+rcx*1+0x10]
   1805e1f65:	e8 16 ed 09 00       	call   0x180680c80
   1805e1f6a:	4c 8b e0             	mov    r12,rax
   1805e1f6d:	48 85 db             	test   rbx,rbx
   1805e1f70:	75 2c                	jne    0x1805e1f9e
   1805e1f72:	48 8b 87 d0 0e 00 00 	mov    rax,QWORD PTR [rdi+0xed0]
   1805e1f79:	b2 01                	mov    dl,0x1
   1805e1f7b:	48 85 c0             	test   rax,rax
   1805e1f7e:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1805e1f82:	49 0f 44 cd          	cmove  rcx,r13
   1805e1f86:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1805e1f89:	ff 50 20             	call   QWORD PTR [rax+0x20]
   1805e1f8c:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   1805e1f90:	48 8b c8             	mov    rcx,rax
   1805e1f93:	4c 8b 00             	mov    r8,QWORD PTR [rax]
   1805e1f96:	41 ff 50 28          	call   QWORD PTR [r8+0x28]
   1805e1f9a:	48 8b 5d 67          	mov    rbx,QWORD PTR [rbp+0x67]
   1805e1f9e:	48 8d 55 17          	lea    rdx,[rbp+0x17]
   1805e1fa2:	48 89 5d 17          	mov    QWORD PTR [rbp+0x17],rbx
   1805e1fa6:	49 8b cc             	mov    rcx,r12
   1805e1fa9:	e8 c2 e5 09 00       	call   0x180680570
   1805e1fae:	a8 02                	test   al,0x2
   1805e1fb0:	74 27                	je     0x1805e1fd9
   1805e1fb2:	83 fe ff             	cmp    esi,0xffffffff
   1805e1fb5:	74 22                	je     0x1805e1fd9
   1805e1fb7:	8b d6                	mov    edx,esi
   1805e1fb9:	48 8d 8f 40 0f 00 00 	lea    rcx,[rdi+0xf40]
   1805e1fc0:	e8 9b 46 03 00       	call   0x180616660
   1805e1fc5:	8b d6                	mov    edx,esi
   1805e1fc7:	48 8d 8f 40 0f 00 00 	lea    rcx,[rdi+0xf40]
   1805e1fce:	e8 5d cb 00 00       	call   0x1805eeb30
   1805e1fd3:	ff 8f 54 0f 00 00    	dec    DWORD PTR [rdi+0xf54]
   1805e1fd9:	41 8b f7             	mov    esi,r15d
   1805e1fdc:	41 83 ff ff          	cmp    r15d,0xffffffff
   1805e1fe0:	0f 85 4c ff ff ff    	jne    0x1805e1f32
   1805e1fe6:	4c 8b 7d 1f          	mov    r15,QWORD PTR [rbp+0x1f]
   1805e1fea:	4c 8d 25 df 22 52 02 	lea    r12,[rip+0x25222df]        # 0x182b042d0
   1805e1ff1:	48 8d 1d 3c 2b 52 02 	lea    rbx,[rip+0x2522b3c]        # 0x182b04b34
   1805e1ff8:	4d 85 ff             	test   r15,r15
   1805e1ffb:	0f 84 91 00 00 00    	je     0x1805e2092
   1805e2001:	49 8b 4f 10          	mov    rcx,QWORD PTR [r15+0x10]
   1805e2005:	e8 a6 bc ed 01       	call   0x1824bdcb0
   1805e200a:	48 8b f0             	mov    rsi,rax
   1805e200d:	e9 83 00 00 00       	jmp    0x1805e2095
   1805e2012:	4c 8b 75 a7          	mov    r14,QWORD PTR [rbp-0x59]
   1805e2016:	4d 85 f6             	test   r14,r14
   1805e2019:	74 58                	je     0x1805e2073
   1805e201b:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1805e201e:	49 8b ce             	mov    rcx,r14
   1805e2021:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   1805e2027:	4c 8d 25 a2 22 52 02 	lea    r12,[rip+0x25222a2]        # 0x182b042d0
   1805e202e:	84 c0                	test   al,al
   1805e2030:	75 51                	jne    0x1805e2083
   1805e2032:	8b 15 58 8c 5e 03    	mov    edx,DWORD PTR [rip+0x35e8c58]        # 0x183bcac90
   1805e2038:	48 8d 05 61 2a 52 02 	lea    rax,[rip+0x2522a61]        # 0x182b04aa0
   1805e203f:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   1805e2043:	4c 8d 45 f7          	lea    r8,[rbp-0x9]
   1805e2047:	f2 0f 10 4d bf       	movsd  xmm1,QWORD PTR [rbp-0x41]
   1805e204c:	48 8b cf             	mov    rcx,rdi
   1805e204f:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1805e2052:	48 c7 45 b7 3a 15 00 	mov    QWORD PTR [rbp-0x49],0x153a
   1805e2059:	00 
   1805e205a:	4c 89 65 af          	mov    QWORD PTR [rbp-0x51],r12
   1805e205e:	0f 10 45 af          	movups xmm0,XMMWORD PTR [rbp-0x51]
   1805e2062:	f2 0f 11 4d 07       	movsd  QWORD PTR [rbp+0x7],xmm1
   1805e2067:	0f 29 45 f7          	movaps XMMWORD PTR [rbp-0x9],xmm0
   1805e206b:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1805e2071:	eb 10                	jmp    0x1805e2083
   1805e2073:	4d 3b fe             	cmp    r15,r14
   1805e2076:	0f 85 6e ff ff ff    	jne    0x1805e1fea
   1805e207c:	4c 8d 25 4d 22 52 02 	lea    r12,[rip+0x252224d]        # 0x182b042d0
   1805e2083:	80 7d 67 00          	cmp    BYTE PTR [rbp+0x67],0x0
   1805e2087:	0f 84 ab 01 00 00    	je     0x1805e2238
   1805e208d:	e9 5f ff ff ff       	jmp    0x1805e1ff1
   1805e2092:	48 8b f3             	mov    rsi,rbx
   1805e2095:	4d 85 f6             	test   r14,r14
   1805e2098:	74 0c                	je     0x1805e20a6
   1805e209a:	49 8b 4e 10          	mov    rcx,QWORD PTR [r14+0x10]
   1805e209e:	e8 0d bc ed 01       	call   0x1824bdcb0
   1805e20a3:	48 8b d8             	mov    rbx,rax
   1805e20a6:	4c 8b ce             	mov    r9,rsi
   1805e20a9:	48 8d 15 90 2a 52 02 	lea    rdx,[rip+0x2522a90]        # 0x182b04b40
   1805e20b0:	4c 8b c3             	mov    r8,rbx
   1805e20b3:	48 8b cf             	mov    rcx,rdi
   1805e20b6:	e8 95 02 04 00       	call   0x180622350
   1805e20bb:	81 a7 10 0f 00 00 ff 	and    DWORD PTR [rdi+0xf10],0xfffe7fff
   1805e20c2:	7f fe ff 
   1805e20c5:	49 8b d7             	mov    rdx,r15
   1805e20c8:	48 8b cf             	mov    rcx,rdi
   1805e20cb:	e8 10 07 03 00       	call   0x1806127e0
   1805e20d0:	83 7d 77 00          	cmp    DWORD PTR [rbp+0x77],0x0
   1805e20d4:	0f 84 bb 00 00 00    	je     0x1805e2195
   1805e20da:	44 8b 05 9b 8b 5e 03 	mov    r8d,DWORD PTR [rip+0x35e8b9b]        # 0x183bcac7c
   1805e20e1:	41 83 f8 ff          	cmp    r8d,0xffffffff
   1805e20e5:	0f 84 aa 00 00 00    	je     0x1805e2195
   1805e20eb:	80 bf 34 0d 00 00 00 	cmp    BYTE PTR [rdi+0xd34],0x0
   1805e20f2:	41 b9 01 00 00 00    	mov    r9d,0x1
   1805e20f8:	8b 05 5a 8b 5e 03    	mov    eax,DWORD PTR [rip+0x35e8b5a]        # 0x183bcac58
   1805e20fe:	74 4c                	je     0x1805e214c
   1805e2100:	44 3b c0             	cmp    r8d,eax
   1805e2103:	0f 84 8c 00 00 00    	je     0x1805e2195
   1805e2109:	41 0f b7 c8          	movzx  ecx,r8w
   1805e210d:	8b c1                	mov    eax,ecx
   1805e210f:	83 e1 1f             	and    ecx,0x1f
   1805e2112:	48 c1 e8 05          	shr    rax,0x5
   1805e2116:	48 8d 14 87          	lea    rdx,[rdi+rax*4]
   1805e211a:	41 8b c1             	mov    eax,r9d
   1805e211d:	d3 e0                	shl    eax,cl
   1805e211f:	f7 d0                	not    eax
   1805e2121:	21 82 e8 0c 00 00    	and    DWORD PTR [rdx+0xce8],eax
   1805e2127:	8b 05 2b 8b 5e 03    	mov    eax,DWORD PTR [rip+0x35e8b2b]        # 0x183bcac58
   1805e212d:	44 3b c0             	cmp    r8d,eax
   1805e2130:	74 63                	je     0x1805e2195
   1805e2132:	41 0f b7 c8          	movzx  ecx,r8w
   1805e2136:	8b c1                	mov    eax,ecx
   1805e2138:	83 e1 1f             	and    ecx,0x1f
   1805e213b:	48 c1 e8 05          	shr    rax,0x5
   1805e213f:	41 d3 e1             	shl    r9d,cl
   1805e2142:	44 09 8c 87 0c 0d 00 	or     DWORD PTR [rdi+rax*4+0xd0c],r9d
   1805e2149:	00 
   1805e214a:	eb 49                	jmp    0x1805e2195
   1805e214c:	44 3b c0             	cmp    r8d,eax
   1805e214f:	74 44                	je     0x1805e2195
   1805e2151:	41 0f b7 c8          	movzx  ecx,r8w
   1805e2155:	8b c1                	mov    eax,ecx
   1805e2157:	83 e1 1f             	and    ecx,0x1f
   1805e215a:	48 c1 e8 05          	shr    rax,0x5
   1805e215e:	48 8d 14 87          	lea    rdx,[rdi+rax*4]
   1805e2162:	41 8b c1             	mov    eax,r9d
   1805e2165:	d3 e0                	shl    eax,cl
   1805e2167:	f7 d0                	not    eax
   1805e2169:	21 82 58 0c 00 00    	and    DWORD PTR [rdx+0xc58],eax
   1805e216f:	8b 05 e3 8a 5e 03    	mov    eax,DWORD PTR [rip+0x35e8ae3]        # 0x183bcac58
   1805e2175:	44 3b c0             	cmp    r8d,eax
   1805e2178:	74 1b                	je     0x1805e2195
   1805e217a:	41 0f b7 c8          	movzx  ecx,r8w
   1805e217e:	8b c1                	mov    eax,ecx
   1805e2180:	83 e1 1f             	and    ecx,0x1f
   1805e2183:	41 d3 e1             	shl    r9d,cl
   1805e2186:	48 c1 e8 05          	shr    rax,0x5
   1805e218a:	41 f7 d1             	not    r9d
   1805e218d:	44 21 8c 87 a0 0c 00 	and    DWORD PTR [rdi+rax*4+0xca0],r9d
   1805e2194:	00 
   1805e2195:	4d 85 ff             	test   r15,r15
   1805e2198:	75 7d                	jne    0x1805e2217
   1805e219a:	8b 15 f0 8a 5e 03    	mov    edx,DWORD PTR [rip+0x35e8af0]        # 0x183bcac90
   1805e21a0:	48 8b cf             	mov    rcx,rdi
   1805e21a3:	e8 d8 22 01 00       	call   0x1805f4480
   1805e21a8:	84 c0                	test   al,al
   1805e21aa:	75 3f                	jne    0x1805e21eb
   1805e21ac:	8b 15 c6 8a 5e 03    	mov    edx,DWORD PTR [rip+0x35e8ac6]        # 0x183bcac78
   1805e21b2:	48 8d 05 e7 28 52 02 	lea    rax,[rip+0x25228e7]        # 0x182b04aa0
   1805e21b9:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   1805e21bd:	4c 8d 45 f7          	lea    r8,[rbp-0x9]
   1805e21c1:	f2 0f 10 4d bf       	movsd  xmm1,QWORD PTR [rbp-0x41]
   1805e21c6:	48 8b cf             	mov    rcx,rdi
   1805e21c9:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1805e21cc:	48 c7 45 b7 50 15 00 	mov    QWORD PTR [rbp-0x49],0x1550
   1805e21d3:	00 
   1805e21d4:	4c 89 65 af          	mov    QWORD PTR [rbp-0x51],r12
   1805e21d8:	0f 10 45 af          	movups xmm0,XMMWORD PTR [rbp-0x51]
   1805e21dc:	f2 0f 11 4d 07       	movsd  QWORD PTR [rbp+0x7],xmm1
   1805e21e1:	0f 29 45 f7          	movaps XMMWORD PTR [rbp-0x9],xmm0
   1805e21e5:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1805e21eb:	80 7d 7f 00          	cmp    BYTE PTR [rbp+0x7f],0x0
   1805e21ef:	74 12                	je     0x1805e2203
   1805e21f1:	48 8d 8f 60 10 00 00 	lea    rcx,[rdi+0x1060]
   1805e21f8:	4c 8b c7             	mov    r8,rdi
   1805e21fb:	49 8b d6             	mov    rdx,r14
   1805e21fe:	e8 5d b5 00 00       	call   0x1805ed760
   1805e2203:	48 8d 8f 48 10 00 00 	lea    rcx,[rdi+0x1048]
   1805e220a:	4c 8b c7             	mov    r8,rdi
   1805e220d:	49 8b d6             	mov    rdx,r14
   1805e2210:	e8 4b b5 00 00       	call   0x1805ed760
   1805e2215:	eb 21                	jmp    0x1805e2238
   1805e2217:	49 8b 07             	mov    rax,QWORD PTR [r15]
   1805e221a:	49 8b cf             	mov    rcx,r15
   1805e221d:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   1805e2223:	b9 00 80 00 00       	mov    ecx,0x8000
   1805e2228:	ba 00 00 01 00       	mov    edx,0x10000
   1805e222d:	84 c0                	test   al,al
   1805e222f:	0f 45 ca             	cmovne ecx,edx
   1805e2232:	09 8f 10 0f 00 00    	or     DWORD PTR [rdi+0xf10],ecx
   1805e2238:	4d 85 ff             	test   r15,r15
   1805e223b:	48 8b 9c 24 e8 00 00 	mov    rbx,QWORD PTR [rsp+0xe8]
   1805e2242:	00 
   1805e2243:	0f 95 c0             	setne  al
   1805e2246:	48 81 c4 a0 00 00 00 	add    rsp,0xa0
   1805e224d:	41 5f                	pop    r15
   1805e224f:	41 5e                	pop    r14
   1805e2251:	41 5d                	pop    r13
   1805e2253:	41 5c                	pop    r12
   1805e2255:	5f                   	pop    rdi
   1805e2256:	5e                   	pop    rsi
   1805e2257:	5d                   	pop    rbp
   1805e2258:	c3                   	ret
