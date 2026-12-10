
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000181d72c80 <.text+0x1d71c80>:
   181d72c80:	40 55                	rex push rbp
   181d72c82:	53                   	push   rbx
   181d72c83:	56                   	push   rsi
   181d72c84:	48 8d 6c 24 90       	lea    rbp,[rsp-0x70]
   181d72c89:	48 81 ec 70 01 00 00 	sub    rsp,0x170
   181d72c90:	48 8d 05 49 39 28 01 	lea    rax,[rip+0x1283949]        # 0x182ff65e0
   181d72c97:	48 c7 44 24 48 f2 05 	mov    QWORD PTR [rsp+0x48],0x5f2
   181d72c9e:	00 00 
   181d72ca0:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   181d72ca5:	4c 8d 44 24 70       	lea    r8,[rsp+0x70]
   181d72caa:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   181d72caf:	48 8d 05 82 c0 28 01 	lea    rax,[rip+0x128c082]        # 0x182ffed38
   181d72cb6:	48 8b f1             	mov    rsi,rcx
   181d72cb9:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   181d72cbe:	48 8d 15 23 6d aa 01 	lea    rdx,[rip+0x1aa6d23]        # 0x1838199e8
   181d72cc5:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   181d72ccb:	48 8d 0d 7e c0 28 01 	lea    rcx,[rip+0x128c07e]        # 0x182ffed50
   181d72cd2:	f2 0f 11 4d 80       	movsd  QWORD PTR [rbp-0x80],xmm1
   181d72cd7:	0f 29 44 24 70       	movaps XMMWORD PTR [rsp+0x70],xmm0
   181d72cdc:	ff 15 2e 05 c3 00    	call   QWORD PTR [rip+0xc3052e]        # 0x1829a3210
   181d72ce2:	48 83 3d 0e 71 7d 02 	cmp    QWORD PTR [rip+0x27d710e],0x0        # 0x184549df8
   181d72ce9:	00 
   181d72cea:	48 8b d8             	mov    rbx,rax
   181d72ced:	0f 84 80 06 00 00    	je     0x181d73373

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000181d72cf3 <.text+0x1d71cf3>:
   181d72cf3:	48 89 bc 24 90 01 00 	mov    QWORD PTR [rsp+0x190],rdi
   181d72cfa:	00 
   181d72cfb:	4c 89 a4 24 68 01 00 	mov    QWORD PTR [rsp+0x168],r12
   181d72d02:	00 
   181d72d03:	4c 89 ac 24 60 01 00 	mov    QWORD PTR [rsp+0x160],r13
   181d72d0a:	00 
   181d72d0b:	4c 89 b4 24 58 01 00 	mov    QWORD PTR [rsp+0x158],r14
   181d72d12:	00 
   181d72d13:	4c 89 bc 24 50 01 00 	mov    QWORD PTR [rsp+0x150],r15
   181d72d1a:	00 
   181d72d1b:	4c 8b 3d 26 5b 7d 02 	mov    r15,QWORD PTR [rip+0x27d5b26]        # 0x184548848
   181d72d22:	4d 85 ff             	test   r15,r15
   181d72d25:	74 1b                	je     0x181d72d42
   181d72d27:	49 8b 07             	mov    rax,QWORD PTR [r15]
   181d72d2a:	48 8d 15 1f c0 28 01 	lea    rdx,[rip+0x128c01f]        # 0x182ffed50
   181d72d31:	49 8b cf             	mov    rcx,r15
   181d72d34:	ff 10                	call   QWORD PTR [rax]
   181d72d36:	49 8b 07             	mov    rax,QWORD PTR [r15]
   181d72d39:	48 8b d6             	mov    rdx,rsi
   181d72d3c:	49 8b cf             	mov    rcx,r15
   181d72d3f:	ff 50 10             	call   QWORD PTR [rax+0x10]
   181d72d42:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   181d72d45:	48 8d 95 a0 00 00 00 	lea    rdx,[rbp+0xa0]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000181d72d4c <.text+0x1d71d4c>:
   181d72d4c:	0f 29 b4 24 40 01 00 	movaps XMMWORD PTR [rsp+0x140],xmm6
   181d72d53:	00 
   181d72d54:	48 8b ce             	mov    rcx,rsi
   181d72d57:	0f 29 bc 24 30 01 00 	movaps XMMWORD PTR [rsp+0x130],xmm7
   181d72d5e:	00 
   181d72d5f:	44 0f 29 84 24 20 01 	movaps XMMWORD PTR [rsp+0x120],xmm8
   181d72d66:	00 00 
   181d72d68:	ff 90 e0 0a 00 00    	call   QWORD PTR [rax+0xae0]
   181d72d6e:	48 8b 95 a0 00 00 00 	mov    rdx,QWORD PTR [rbp+0xa0]
   181d72d75:	48 8d 8e 28 0b 00 00 	lea    rcx,[rsi+0xb28]
   181d72d7c:	4c 8b e8             	mov    r13,rax
   181d72d7f:	e8 ec da 92 00       	call   0x1826a0870
   181d72d84:	4c 8d b6 08 0b 00 00 	lea    r14,[rsi+0xb08]
   181d72d8b:	49 8b 56 08          	mov    rdx,QWORD PTR [r14+0x8]
   181d72d8f:	41 8b 0e             	mov    ecx,DWORD PTR [r14]
   181d72d92:	e8 19 4b 93 00       	call   0x1826a78b0
   181d72d97:	41 bc ff ff ff ff    	mov    r12d,0xffffffff
   181d72d9d:	4c 3b e8             	cmp    r13,rax
   181d72da0:	0f 84 c8 01 00 00    	je     0x181d72f6e
   181d72da6:	48 8b ce             	mov    rcx,rsi
   181d72da9:	e8 c2 50 0b ff       	call   0x180e27e70
   181d72dae:	48 85 c0             	test   rax,rax
   181d72db1:	0f 84 c7 00 00 00    	je     0x181d72e7e
   181d72db7:	48 8b ce             	mov    rcx,rsi
   181d72dba:	e8 b1 50 0b ff       	call   0x180e27e70
   181d72dbf:	ba 02 00 00 00       	mov    edx,0x2
   181d72dc4:	48 8b c8             	mov    rcx,rax
   181d72dc7:	e8 84 1b 88 fe       	call   0x1805f4950
   181d72dcc:	84 c0                	test   al,al
   181d72dce:	0f 84 aa 00 00 00    	je     0x181d72e7e
   181d72dd4:	48 8b ce             	mov    rcx,rsi
   181d72dd7:	e8 b4 9d 0a ff       	call   0x180e1cb90
   181d72ddc:	0f 57 ff             	xorps  xmm7,xmm7
   181d72ddf:	45 0f 57 c0          	xorps  xmm8,xmm8
   181d72de3:	f2 0f 10 10          	movsd  xmm2,QWORD PTR [rax]
   181d72de7:	f3 0f 10 40 08       	movss  xmm0,DWORD PTR [rax+0x8]
   181d72dec:	0f 28 ca             	movaps xmm1,xmm2
   181d72def:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   181d72df3:	f2 0f 11 54 24 40    	movsd  QWORD PTR [rsp+0x40],xmm2
   181d72df9:	f3 0f 5a f9          	cvtss2sd xmm7,xmm1
   181d72dfd:	0f 5a f0             	cvtps2pd xmm6,xmm0
   181d72e00:	f3 44 0f 5a c2       	cvtss2sd xmm8,xmm2
   181d72e05:	4d 85 ed             	test   r13,r13
   181d72e08:	74 0c                	je     0x181d72e16
   181d72e0a:	41 8b 7d 60          	mov    edi,DWORD PTR [r13+0x60]
   181d72e0e:	89 bd 98 00 00 00    	mov    DWORD PTR [rbp+0x98],edi
   181d72e14:	eb 07                	jmp    0x181d72e1d
   181d72e16:	44 89 a5 98 00 00 00 	mov    DWORD PTR [rbp+0x98],r12d
   181d72e1d:	49 8b 56 08          	mov    rdx,QWORD PTR [r14+0x8]
   181d72e21:	41 8b 0e             	mov    ecx,DWORD PTR [r14]
   181d72e24:	e8 87 4a 93 00       	call   0x1826a78b0
   181d72e29:	48 85 c0             	test   rax,rax
   181d72e2c:	74 11                	je     0x181d72e3f
   181d72e2e:	49 8b 56 08          	mov    rdx,QWORD PTR [r14+0x8]
   181d72e32:	41 8b 0e             	mov    ecx,DWORD PTR [r14]
   181d72e35:	e8 76 4a 93 00       	call   0x1826a78b0
   181d72e3a:	8b 78 60             	mov    edi,DWORD PTR [rax+0x60]
   181d72e3d:	eb 03                	jmp    0x181d72e42
   181d72e3f:	41 8b fc             	mov    edi,r12d
   181d72e42:	48 8b ce             	mov    rcx,rsi
   181d72e45:	e8 26 50 0b ff       	call   0x180e27e70
   181d72e4a:	f2 0f 11 74 24 38    	movsd  QWORD PTR [rsp+0x38],xmm6
   181d72e50:	4c 8d 05 29 bf 28 01 	lea    r8,[rip+0x128bf29]        # 0x182ffed80
   181d72e57:	f2 0f 11 7c 24 30    	movsd  QWORD PTR [rsp+0x30],xmm7
   181d72e5d:	48 8b c8             	mov    rcx,rax
   181d72e60:	8b 85 98 00 00 00    	mov    eax,DWORD PTR [rbp+0x98]
   181d72e66:	44 8b cf             	mov    r9d,edi
   181d72e69:	f2 44 0f 11 44 24 28 	movsd  QWORD PTR [rsp+0x28],xmm8
   181d72e70:	ba 01 00 00 00       	mov    edx,0x1
   181d72e75:	89 44 24 20          	mov    DWORD PTR [rsp+0x20],eax
   181d72e79:	e8 f2 f3 8a fe       	call   0x180622270
   181d72e7e:	49 8b 56 08          	mov    rdx,QWORD PTR [r14+0x8]
   181d72e82:	41 8b 0e             	mov    ecx,DWORD PTR [r14]
   181d72e85:	e8 26 4a 93 00       	call   0x1826a78b0
   181d72e8a:	49 8b d5             	mov    rdx,r13
   181d72e8d:	48 89 85 98 00 00 00 	mov    QWORD PTR [rbp+0x98],rax
   181d72e94:	49 8b ce             	mov    rcx,r14
   181d72e97:	e8 d4 d9 92 00       	call   0x1826a0870
   181d72e9c:	4d 85 ed             	test   r13,r13
   181d72e9f:	0f 85 a8 00 00 00    	jne    0x181d72f4d
   181d72ea5:	48 8b 0d 2c cd 58 02 	mov    rcx,QWORD PTR [rip+0x258cd2c]        # 0x1842ffbd8
   181d72eac:	44 38 69 58          	cmp    BYTE PTR [rcx+0x58],r13b
   181d72eb0:	0f 84 a2 00 00 00    	je     0x181d72f58
   181d72eb6:	48 8b 16             	mov    rdx,QWORD PTR [rsi]
   181d72eb9:	48 8b ce             	mov    rcx,rsi
   181d72ebc:	ff 92 38 05 00 00    	call   QWORD PTR [rdx+0x538]
   181d72ec2:	84 c0                	test   al,al
   181d72ec4:	0f 84 8e 00 00 00    	je     0x181d72f58
   181d72eca:	48 8b ce             	mov    rcx,rsi
   181d72ecd:	e8 be 9c 0a ff       	call   0x180e1cb90
   181d72ed2:	48 8d 95 a8 00 00 00 	lea    rdx,[rbp+0xa8]
   181d72ed9:	48 8b ce             	mov    rcx,rsi
   181d72edc:	f2 0f 10 30          	movsd  xmm6,QWORD PTR [rax]
   181d72ee0:	8b 78 08             	mov    edi,DWORD PTR [rax+0x8]
   181d72ee3:	e8 e8 c4 0a ff       	call   0x180e1f3d0
   181d72ee8:	66 0f 6e c7          	movd   xmm0,edi
   181d72eec:	48 8d 15 b3 e0 c4 00 	lea    rdx,[rip+0xc4e0b3]        # 0x1829c0fa6
   181d72ef3:	0f 5a d0             	cvtps2pd xmm2,xmm0
   181d72ef6:	4c 8b c2             	mov    r8,rdx
   181d72ef9:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   181d72efc:	48 8b 46 10          	mov    rax,QWORD PTR [rsi+0x10]
   181d72f00:	48 85 c9             	test   rcx,rcx
   181d72f03:	4c 0f 45 c1          	cmovne r8,rcx
   181d72f07:	0f 28 ce             	movaps xmm1,xmm6
   181d72f0a:	f2 0f 11 74 24 40    	movsd  QWORD PTR [rsp+0x40],xmm6
   181d72f10:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
   181d72f14:	0f 57 db             	xorps  xmm3,xmm3
   181d72f17:	48 85 c9             	test   rcx,rcx
   181d72f1a:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   181d72f1e:	0f 57 c0             	xorps  xmm0,xmm0
   181d72f21:	f2 0f 11 54 24 28    	movsd  QWORD PTR [rsp+0x28],xmm2
   181d72f27:	f3 0f 5a de          	cvtss2sd xmm3,xmm6
   181d72f2b:	48 0f 45 d1          	cmovne rdx,rcx
   181d72f2f:	48 8d 0d 8a be 28 01 	lea    rcx,[rip+0x128be8a]        # 0x182ffedc0
   181d72f36:	f3 0f 5a c1          	cvtss2sd xmm0,xmm1
   181d72f3a:	66 49 0f 7e d9       	movq   r9,xmm3
   181d72f3f:	f2 0f 11 44 24 20    	movsd  QWORD PTR [rsp+0x20],xmm0
   181d72f45:	ff 15 0d 04 c3 00    	call   QWORD PTR [rip+0xc3040d]        # 0x1829a3358
   181d72f4b:	eb 0b                	jmp    0x181d72f58
   181d72f4d:	41 0f 10 06          	movups xmm0,XMMWORD PTR [r14]
   181d72f51:	0f 11 86 18 0b 00 00 	movups XMMWORD PTR [rsi+0xb18],xmm0
   181d72f58:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   181d72f5b:	49 8b d5             	mov    rdx,r13
   181d72f5e:	4c 8b 85 98 00 00 00 	mov    r8,QWORD PTR [rbp+0x98]
   181d72f65:	48 8b ce             	mov    rcx,rsi
   181d72f68:	ff 90 b8 0a 00 00    	call   QWORD PTR [rax+0xab8]
   181d72f6e:	e8 fd bf 87 fe       	call   0x1805eef70
   181d72f73:	48 85 c0             	test   rax,rax
   181d72f76:	74 51                	je     0x181d72fc9
   181d72f78:	e8 f3 bf 87 fe       	call   0x1805eef70
   181d72f7d:	80 78 11 00          	cmp    BYTE PTR [rax+0x11],0x0
   181d72f81:	75 46                	jne    0x181d72fc9
   181d72f83:	e8 e8 bf 87 fe       	call   0x1805eef70
   181d72f88:	48 8d 0d 81 3d 29 01 	lea    rcx,[rip+0x1293d81]        # 0x183006d10
   181d72f8f:	48 89 75 98          	mov    QWORD PTR [rbp-0x68],rsi
   181d72f93:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
   181d72f97:	4c 8d 45 90          	lea    r8,[rbp-0x70]
   181d72f9b:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   181d72f9f:	48 8b d6             	mov    rdx,rsi
   181d72fa2:	48 89 4d c8          	mov    QWORD PTR [rbp-0x38],rcx
   181d72fa6:	48 8b c8             	mov    rcx,rax
   181d72fa9:	e8 42 70 87 fe       	call   0x1805e9ff0
   181d72fae:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
   181d72fb2:	48 85 c9             	test   rcx,rcx
   181d72fb5:	74 1a                	je     0x181d72fd1
   181d72fb7:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   181d72fba:	48 8d 55 90          	lea    rdx,[rbp-0x70]
   181d72fbe:	48 3b ca             	cmp    rcx,rdx
   181d72fc1:	0f 95 c2             	setne  dl
   181d72fc4:	ff 50 20             	call   QWORD PTR [rax+0x20]
   181d72fc7:	eb 08                	jmp    0x181d72fd1
   181d72fc9:	48 8b ce             	mov    rcx,rsi
   181d72fcc:	e8 7f e6 fc ff       	call   0x181d41650
   181d72fd1:	48 8b ce             	mov    rcx,rsi
   181d72fd4:	e8 b7 4e 0b ff       	call   0x180e27e90
   181d72fd9:	48 85 c0             	test   rax,rax
   181d72fdc:	74 30                	je     0x181d7300e
   181d72fde:	48 8b c8             	mov    rcx,rax
   181d72fe1:	e8 8a fc 87 fe       	call   0x1805f2c70
   181d72fe6:	48 85 c0             	test   rax,rax
   181d72fe9:	74 23                	je     0x181d7300e
   181d72feb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   181d72fee:	48 8b c8             	mov    rcx,rax
   181d72ff1:	ff 52 18             	call   QWORD PTR [rdx+0x18]
   181d72ff4:	83 f8 02             	cmp    eax,0x2
   181d72ff7:	75 15                	jne    0x181d7300e
   181d72ff9:	45 33 c0             	xor    r8d,r8d
   181d72ffc:	33 d2                	xor    edx,edx
   181d72ffe:	48 8b ce             	mov    rcx,rsi
   181d73001:	e8 aa 3c 3f 00       	call   0x182166cb0
   181d73006:	48 8b f8             	mov    rdi,rax
   181d73009:	45 33 ed             	xor    r13d,r13d
   181d7300c:	eb 06                	jmp    0x181d73014
   181d7300e:	45 33 ed             	xor    r13d,r13d
   181d73011:	41 8b fd             	mov    edi,r13d
   181d73014:	48 8b 05 35 48 62 02 	mov    rax,QWORD PTR [rip+0x2624835]        # 0x184397850
   181d7301b:	48 39 86 40 0b 00 00 	cmp    QWORD PTR [rsi+0xb40],rax
   181d73022:	49 8b c5             	mov    rax,r13
   181d73025:	75 07                	jne    0x181d7302e
   181d73027:	48 8b 86 38 0b 00 00 	mov    rax,QWORD PTR [rsi+0xb38]
   181d7302e:	48 3b f8             	cmp    rdi,rax
   181d73031:	0f 84 e1 00 00 00    	je     0x181d73118
   181d73037:	48 8b ce             	mov    rcx,rsi
   181d7303a:	e8 31 4e 0b ff       	call   0x180e27e70
   181d7303f:	48 85 c0             	test   rax,rax
   181d73042:	0f 84 b4 00 00 00    	je     0x181d730fc
   181d73048:	48 8b ce             	mov    rcx,rsi
   181d7304b:	e8 20 4e 0b ff       	call   0x180e27e70
   181d73050:	ba 02 00 00 00       	mov    edx,0x2
   181d73055:	48 8b c8             	mov    rcx,rax
   181d73058:	e8 f3 18 88 fe       	call   0x1805f4950
   181d7305d:	84 c0                	test   al,al
   181d7305f:	0f 84 97 00 00 00    	je     0x181d730fc
   181d73065:	48 8b ce             	mov    rcx,rsi
   181d73068:	e8 23 9b 0a ff       	call   0x180e1cb90
   181d7306d:	0f 57 ff             	xorps  xmm7,xmm7
   181d73070:	45 0f 57 c0          	xorps  xmm8,xmm8
   181d73074:	f2 0f 10 10          	movsd  xmm2,QWORD PTR [rax]
   181d73078:	f3 0f 10 40 08       	movss  xmm0,DWORD PTR [rax+0x8]
   181d7307d:	0f 28 ca             	movaps xmm1,xmm2
   181d73080:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   181d73084:	f2 0f 11 54 24 40    	movsd  QWORD PTR [rsp+0x40],xmm2
   181d7308a:	f3 0f 5a f9          	cvtss2sd xmm7,xmm1
   181d7308e:	0f 5a f0             	cvtps2pd xmm6,xmm0
   181d73091:	f3 44 0f 5a c2       	cvtss2sd xmm8,xmm2
   181d73096:	48 85 ff             	test   rdi,rdi
   181d73099:	74 05                	je     0x181d730a0
   181d7309b:	44 8b 2f             	mov    r13d,DWORD PTR [rdi]
   181d7309e:	eb 03                	jmp    0x181d730a3
   181d730a0:	45 8b ec             	mov    r13d,r12d
   181d730a3:	48 8b 05 a6 47 62 02 	mov    rax,QWORD PTR [rip+0x26247a6]        # 0x184397850
   181d730aa:	48 39 86 40 0b 00 00 	cmp    QWORD PTR [rsi+0xb40],rax
   181d730b1:	75 0f                	jne    0x181d730c2
   181d730b3:	48 8b 86 38 0b 00 00 	mov    rax,QWORD PTR [rsi+0xb38]
   181d730ba:	48 85 c0             	test   rax,rax
   181d730bd:	74 03                	je     0x181d730c2
   181d730bf:	44 8b 20             	mov    r12d,DWORD PTR [rax]
   181d730c2:	48 8b ce             	mov    rcx,rsi
   181d730c5:	e8 a6 4d 0b ff       	call   0x180e27e70
   181d730ca:	f2 0f 11 74 24 38    	movsd  QWORD PTR [rsp+0x38],xmm6
   181d730d0:	4c 8d 05 29 bd 28 01 	lea    r8,[rip+0x128bd29]        # 0x182ffee00
   181d730d7:	f2 0f 11 7c 24 30    	movsd  QWORD PTR [rsp+0x30],xmm7
   181d730dd:	48 8b c8             	mov    rcx,rax
   181d730e0:	f2 44 0f 11 44 24 28 	movsd  QWORD PTR [rsp+0x28],xmm8
   181d730e7:	45 8b cc             	mov    r9d,r12d
   181d730ea:	ba 01 00 00 00       	mov    edx,0x1
   181d730ef:	44 89 6c 24 20       	mov    DWORD PTR [rsp+0x20],r13d
   181d730f4:	e8 77 f1 8a fe       	call   0x180622270
   181d730f9:	45 33 ed             	xor    r13d,r13d
   181d730fc:	48 85 ff             	test   rdi,rdi
   181d730ff:	48 89 be 38 0b 00 00 	mov    QWORD PTR [rsi+0xb38],rdi
   181d73106:	49 8b c5             	mov    rax,r13
   181d73109:	48 0f 45 05 3f 47 62 	cmovne rax,QWORD PTR [rip+0x262473f]        # 0x184397850
   181d73110:	02 
   181d73111:	48 89 86 40 0b 00 00 	mov    QWORD PTR [rsi+0xb40],rax
   181d73118:	0f b6 86 f1 02 00 00 	movzx  eax,BYTE PTR [rsi+0x2f1]
   181d7311f:	44 0f 28 84 24 20 01 	movaps xmm8,XMMWORD PTR [rsp+0x120]
   181d73126:	00 00 
   181d73128:	fe c8                	dec    al
   181d7312a:	0f 28 bc 24 30 01 00 	movaps xmm7,XMMWORD PTR [rsp+0x130]
   181d73131:	00 
   181d73132:	0f 28 b4 24 40 01 00 	movaps xmm6,XMMWORD PTR [rsp+0x140]
   181d73139:	00 
   181d7313a:	3c 01                	cmp    al,0x1
   181d7313c:	0f 87 fb 01 00 00    	ja     0x181d7333d

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000181d73142 <.text+0x1d72142>:
   181d73142:	48 8b 4e 10          	mov    rcx,QWORD PTR [rsi+0x10]
   181d73146:	8b 49 38             	mov    ecx,DWORD PTR [rcx+0x38]
   181d73149:	e8 22 45 cb fe       	call   0x180a27670
   181d7314e:	84 c0                	test   al,al
   181d73150:	0f 85 e7 01 00 00    	jne    0x181d7333d
   181d73156:	48 8b 0d eb b7 07 02 	mov    rcx,QWORD PTR [rip+0x207b7eb]        # 0x183dee948
   181d7315d:	48 8d 95 a8 00 00 00 	lea    rdx,[rbp+0xa8]
   181d73164:	41 b8 03 00 00 00    	mov    r8d,0x3
   181d7316a:	e8 81 86 21 ff       	call   0x180f8b7f0
   181d7316f:	48 8b 85 a8 00 00 00 	mov    rax,QWORD PTR [rbp+0xa8]
   181d73176:	48 85 c0             	test   rax,rax
   181d73179:	0f 84 be 01 00 00    	je     0x181d7333d
   181d7317f:	49 8b 56 08          	mov    rdx,QWORD PTR [r14+0x8]
   181d73183:	4c 8d 60 10          	lea    r12,[rax+0x10]
   181d73187:	41 8b 0e             	mov    ecx,DWORD PTR [r14]
   181d7318a:	e8 21 47 93 00       	call   0x1826a78b0
   181d7318f:	48 85 c0             	test   rax,rax
   181d73192:	74 30                	je     0x181d731c4
   181d73194:	49 8b 56 08          	mov    rdx,QWORD PTR [r14+0x8]
   181d73198:	41 8b 0e             	mov    ecx,DWORD PTR [r14]
   181d7319b:	e8 10 47 93 00       	call   0x1826a78b0
   181d731a0:	41 b1 01             	mov    r9b,0x1
   181d731a3:	44 89 6c 24 28       	mov    DWORD PTR [rsp+0x28],r13d
   181d731a8:	4c 8d 05 c1 f1 d9 00 	lea    r8,[rip+0xd9f1c1]        # 0x182b12370
   181d731af:	c6 44 24 20 05       	mov    BYTE PTR [rsp+0x20],0x5
   181d731b4:	48 8b d0             	mov    rdx,rax
   181d731b7:	49 8b cc             	mov    rcx,r12
   181d731ba:	e8 21 3d 39 00       	call   0x182106ee0
   181d731bf:	e9 41 01 00 00       	jmp    0x181d73305
   181d731c4:	48 8b ce             	mov    rcx,rsi
   181d731c7:	e8 a4 4c 0b ff       	call   0x180e27e70
   181d731cc:	48 8b c8             	mov    rcx,rax
   181d731cf:	e8 4c fa 87 fe       	call   0x1805f2c20
   181d731d4:	85 c0                	test   eax,eax
   181d731d6:	0f 85 29 01 00 00    	jne    0x181d73305
   181d731dc:	48 8b 05 05 ca 58 02 	mov    rax,QWORD PTR [rip+0x258ca05]        # 0x1842ffbe8
   181d731e3:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   181d731e7:	0f 84 fb 00 00 00    	je     0x181d732e8
   181d731ed:	48 83 3d 03 6c 7d 02 	cmp    QWORD PTR [rip+0x27d6c03],0x0        # 0x184549df8
   181d731f4:	00 
   181d731f5:	0f 84 0a 01 00 00    	je     0x181d73305
   181d731fb:	f3 0f 10 15 1d b9 b1 	movss  xmm2,DWORD PTR [rip+0x1b1b91d]        # 0x18388eb20
   181d73202:	01 
   181d73203:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
   181d73207:	f3 0f 10 1d 81 41 c6 	movss  xmm3,DWORD PTR [rip+0xc64181]        # 0x1829d7390
   181d7320e:	00 
   181d7320f:	0f 28 ca             	movaps xmm1,xmm2
   181d73212:	f3 0f 59 0d 16 41 c6 	mulss  xmm1,DWORD PTR [rip+0xc64116]        # 0x1829d7330
   181d73219:	00 
   181d7321a:	f3 0f 58 0d de 39 d9 	addss  xmm1,DWORD PTR [rip+0xd939de]        # 0x182b06c00
   181d73221:	00 
   181d73222:	e8 69 22 86 fe       	call   0x1805d5490
   181d73227:	8b 8e 6c 0b 00 00    	mov    ecx,DWORD PTR [rsi+0xb6c]
   181d7322d:	48 8b f8             	mov    rdi,rax
   181d73230:	89 8d 98 00 00 00    	mov    DWORD PTR [rbp+0x98],ecx
   181d73236:	48 8b ce             	mov    rcx,rsi
   181d73239:	e8 52 99 0a ff       	call   0x180e1cb90
   181d7323e:	f3 0f 10 05 2a af d4 	movss  xmm0,DWORD PTR [rip+0xd4af2a]        # 0x182abe170
   181d73245:	00 
   181d73246:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   181d7324b:	48 89 7c 24 30       	mov    QWORD PTR [rsp+0x30],rdi
   181d73250:	4c 8d 85 98 00 00 00 	lea    r8,[rbp+0x98]
   181d73257:	f3 0f 11 44 24 28    	movss  DWORD PTR [rsp+0x28],xmm0
   181d7325d:	41 b9 01 00 00 00    	mov    r9d,0x1
   181d73263:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   181d73268:	48 8b d0             	mov    rdx,rax
   181d7326b:	48 8b 0d 86 6b 7d 02 	mov    rcx,QWORD PTR [rip+0x27d6b86]        # 0x184549df8
   181d73272:	e8 59 57 93 00       	call   0x1826a89d0
   181d73277:	48 85 c0             	test   rax,rax
   181d7327a:	0f 84 85 00 00 00    	je     0x181d73305
   181d73280:	48 8b ce             	mov    rcx,rsi
   181d73283:	e8 08 99 0a ff       	call   0x180e1cb90
   181d73288:	0f 57 c0             	xorps  xmm0,xmm0
   181d7328b:	44 89 6c 24 30       	mov    DWORD PTR [rsp+0x30],r13d
   181d73290:	4c 8d 05 b5 65 d9 00 	lea    r8,[rip+0xd965b5]        # 0x182b0984c
   181d73297:	49 8b cc             	mov    rcx,r12
   181d7329a:	4c 89 44 24 28       	mov    QWORD PTR [rsp+0x28],r8
   181d7329f:	4c 8d 4c 24 40       	lea    r9,[rsp+0x40]
   181d732a4:	f3 0f 10 50 08       	movss  xmm2,DWORD PTR [rax+0x8]
   181d732a9:	48 8d 54 24 58       	lea    rdx,[rsp+0x58]
   181d732ae:	f3 0f 10 48 04       	movss  xmm1,DWORD PTR [rax+0x4]
   181d732b3:	f3 0f 58 d0          	addss  xmm2,xmm0
   181d732b7:	f3 0f 58 c8          	addss  xmm1,xmm0
   181d732bb:	4c 89 6c 24 20       	mov    QWORD PTR [rsp+0x20],r13
   181d732c0:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   181d732c4:	45 33 c0             	xor    r8d,r8d
   181d732c7:	f3 0f 58 05 b9 40 c6 	addss  xmm0,DWORD PTR [rip+0xc640b9]        # 0x1829d7388
   181d732ce:	00 
   181d732cf:	f3 0f 11 54 24 60    	movss  DWORD PTR [rsp+0x60],xmm2
   181d732d5:	f3 0f 11 4c 24 5c    	movss  DWORD PTR [rsp+0x5c],xmm1
   181d732db:	f3 0f 11 44 24 58    	movss  DWORD PTR [rsp+0x58],xmm0
   181d732e1:	e8 8a 3e 39 00       	call   0x182107170
   181d732e6:	eb 1d                	jmp    0x181d73305
   181d732e8:	48 8b ce             	mov    rcx,rsi
   181d732eb:	e8 a0 98 0a ff       	call   0x180e1cb90
   181d732f0:	48 8b d0             	mov    rdx,rax
   181d732f3:	4c 8d 05 52 65 d9 00 	lea    r8,[rip+0xd96552]        # 0x182b0984c
   181d732fa:	45 33 c9             	xor    r9d,r9d
   181d732fd:	49 8b cc             	mov    rcx,r12
   181d73300:	e8 5b 3d 39 00       	call   0x182107060
   181d73305:	48 8b 05 44 45 62 02 	mov    rax,QWORD PTR [rip+0x2624544]        # 0x184397850
   181d7330c:	48 39 86 40 0b 00 00 	cmp    QWORD PTR [rsi+0xb40],rax
   181d73313:	75 28                	jne    0x181d7333d
   181d73315:	48 8b 96 38 0b 00 00 	mov    rdx,QWORD PTR [rsi+0xb38]
   181d7331c:	48 85 d2             	test   rdx,rdx
   181d7331f:	74 1c                	je     0x181d7333d
   181d73321:	44 89 6c 24 28       	mov    DWORD PTR [rsp+0x28],r13d
   181d73326:	4c 8d 05 43 f0 d9 00 	lea    r8,[rip+0xd9f043]        # 0x182b12370
   181d7332d:	41 b1 01             	mov    r9b,0x1
   181d73330:	c6 44 24 20 05       	mov    BYTE PTR [rsp+0x20],0x5
   181d73335:	49 8b cc             	mov    rcx,r12
   181d73338:	e8 a3 3c 39 00       	call   0x182106fe0
   181d7333d:	4c 8b b4 24 58 01 00 	mov    r14,QWORD PTR [rsp+0x158]
   181d73344:	00 
   181d73345:	4c 8b ac 24 60 01 00 	mov    r13,QWORD PTR [rsp+0x160]
   181d7334c:	00 
   181d7334d:	4c 8b a4 24 68 01 00 	mov    r12,QWORD PTR [rsp+0x168]
   181d73354:	00 
   181d73355:	48 8b bc 24 90 01 00 	mov    rdi,QWORD PTR [rsp+0x190]
   181d7335c:	00 
   181d7335d:	4d 85 ff             	test   r15,r15
   181d73360:	74 09                	je     0x181d7336b

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000181d73362 <.text+0x1d72362>:
   181d73362:	49 8b 07             	mov    rax,QWORD PTR [r15]
   181d73365:	49 8b cf             	mov    rcx,r15
   181d73368:	ff 50 08             	call   QWORD PTR [rax+0x8]
   181d7336b:	4c 8b bc 24 50 01 00 	mov    r15,QWORD PTR [rsp+0x150]
   181d73372:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000181d73373 <.text+0x1d72373>:
   181d73373:	ff d3                	call   rbx
   181d73375:	48 81 c4 70 01 00 00 	add    rsp,0x170
   181d7337c:	5e                   	pop    rsi
   181d7337d:	5b                   	pop    rbx
   181d7337e:	5d                   	pop    rbp
   181d7337f:	c3                   	ret
