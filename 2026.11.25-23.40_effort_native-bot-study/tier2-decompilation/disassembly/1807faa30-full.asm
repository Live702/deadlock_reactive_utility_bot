
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807faa30 <.text+0x7f9a30>:
   1807faa30:	48 8b c4             	mov    rax,rsp
   1807faa33:	48 89 58 20          	mov    QWORD PTR [rax+0x20],rbx
   1807faa37:	f3 0f 11 50 18       	movss  DWORD PTR [rax+0x18],xmm2
   1807faa3c:	55                   	push   rbp
   1807faa3d:	56                   	push   rsi
   1807faa3e:	57                   	push   rdi
   1807faa3f:	48 8d 68 a1          	lea    rbp,[rax-0x5f]
   1807faa43:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
   1807faa4a:	48 8b 99 98 4b 00 00 	mov    rbx,QWORD PTR [rcx+0x4b98]
   1807faa51:	48 8b f2             	mov    rsi,rdx
   1807faa54:	0f 29 70 d8          	movaps XMMWORD PTR [rax-0x28],xmm6
   1807faa58:	48 8b f9             	mov    rdi,rcx
   1807faa5b:	48 8b 41 18          	mov    rax,QWORD PTR [rcx+0x18]
   1807faa5f:	0f 28 f2             	movaps xmm6,xmm2
   1807faa62:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1807faa66:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   1807faa6a:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1807faa6d:	e8 ae 38 21 00       	call   0x180a0e320
   1807faa72:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1807faa76:	e8 45 45 a7 ff       	call   0x18026efc0
   1807faa7b:	66 0f 6e 8b ec 00 00 	movd   xmm1,DWORD PTR [rbx+0xec]
   1807faa82:	00 
   1807faa83:	0f 5b c9             	cvtdq2ps xmm1,xmm1
   1807faa86:	0f 2f c8             	comiss xmm1,xmm0
   1807faa89:	0f 87 8d 04 00 00    	ja     0x1807faf1c
   1807faa8f:	8b 8f f8 4a 00 00    	mov    ecx,DWORD PTR [rdi+0x4af8]
   1807faa95:	83 f9 ff             	cmp    ecx,0xffffffff
   1807faa98:	74 41                	je     0x1807faadb
   1807faa9a:	4c 8b 05 af 14 1d 03 	mov    r8,QWORD PTR [rip+0x31d14af]        # 0x1839cbf50
   1807faaa1:	4d 85 c0             	test   r8,r8
   1807faaa4:	74 35                	je     0x1807faadb
   1807faaa6:	83 f9 fe             	cmp    ecx,0xfffffffe
   1807faaa9:	74 30                	je     0x1807faadb
   1807faaab:	8b d1                	mov    edx,ecx
   1807faaad:	81 e2 ff 7f 00 00    	and    edx,0x7fff
   1807faab3:	8b c2                	mov    eax,edx
   1807faab5:	48 c1 e8 09          	shr    rax,0x9
   1807faab9:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   1807faabd:	4d 85 c9             	test   r9,r9
   1807faac0:	74 19                	je     0x1807faadb
   1807faac2:	8b c2                	mov    eax,edx
   1807faac4:	25 ff 01 00 00       	and    eax,0x1ff
   1807faac9:	48 6b d0 70          	imul   rdx,rax,0x70
   1807faacd:	49 03 d1             	add    rdx,r9
   1807faad0:	74 09                	je     0x1807faadb
   1807faad2:	39 4a 10             	cmp    DWORD PTR [rdx+0x10],ecx
   1807faad5:	0f 84 41 04 00 00    	je     0x1807faf1c
   1807faadb:	f3 0f 10 0d 29 c8 1d 	movss  xmm1,DWORD PTR [rip+0x21dc829]        # 0x1829d730c
   1807faae2:	02 
   1807faae3:	0f 57 c0             	xorps  xmm0,xmm0
   1807faae6:	0f 2f c6             	comiss xmm0,xmm6

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807faae9 <.text+0x7f9ae9>:
   1807faae9:	4c 89 b4 24 c8 00 00 	mov    QWORD PTR [rsp+0xc8],r14
   1807faaf0:	00 
   1807faaf1:	76 18                	jbe    0x1807fab0b
   1807faaf3:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   1807faafa:	f3 0f 10 80 f8 00 00 	movss  xmm0,DWORD PTR [rax+0xf8]
   1807fab01:	00 
   1807fab02:	f3 0f 5e c1          	divss  xmm0,xmm1
   1807fab06:	f3 0f 11 45 77       	movss  DWORD PTR [rbp+0x77],xmm0
   1807fab0b:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   1807fab12:	48 8d 55 77          	lea    rdx,[rbp+0x77]
   1807fab16:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1807fab1a:	f3 0f 10 80 f8 00 00 	movss  xmm0,DWORD PTR [rax+0xf8]
   1807fab21:	00 
   1807fab22:	f3 0f 5e c1          	divss  xmm0,xmm1
   1807fab26:	f3 0f 11 45 67       	movss  DWORD PTR [rbp+0x67],xmm0
   1807fab2b:	e8 90 bd a4 ff       	call   0x1802468c0
   1807fab30:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   1807fab34:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1807fab38:	45 33 f6             	xor    r14d,r14d
   1807fab3b:	0f 28 f0             	movaps xmm6,xmm0
   1807fab3e:	4c 89 75 27          	mov    QWORD PTR [rbp+0x27],r14
   1807fab42:	4c 89 75 2f          	mov    QWORD PTR [rbp+0x2f],r14
   1807fab46:	44 89 75 1f          	mov    DWORD PTR [rbp+0x1f],r14d
   1807fab4a:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   1807fab4e:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1807fab51:	e8 ca 37 21 00       	call   0x180a0e320
   1807fab56:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1807fab5a:	e8 61 44 a7 ff       	call   0x18026efc0
   1807fab5f:	f3 0f 2c c8          	cvttss2si ecx,xmm0
   1807fab63:	b8 1f 85 eb 51       	mov    eax,0x51eb851f
   1807fab68:	f7 e9                	imul   ecx
   1807fab6a:	c1 fa 05             	sar    edx,0x5
   1807fab6d:	8b c2                	mov    eax,edx
   1807fab6f:	c1 e8 1f             	shr    eax,0x1f
   1807fab72:	03 d0                	add    edx,eax
   1807fab74:	6b c2 64             	imul   eax,edx,0x64
   1807fab77:	2b c8                	sub    ecx,eax
   1807fab79:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   1807fab80:	3b 88 f0 00 00 00    	cmp    ecx,DWORD PTR [rax+0xf0]
   1807fab86:	7d 59                	jge    0x1807fabe1
   1807fab88:	48 8b 5f 18          	mov    rbx,QWORD PTR [rdi+0x18]
   1807fab8c:	48 8d 55 f7          	lea    rdx,[rbp-0x9]
   1807fab90:	48 8b cb             	mov    rcx,rbx
   1807fab93:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807fab96:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807fab9c:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   1807faba0:	48 8d 55 f7          	lea    rdx,[rbp-0x9]
   1807faba4:	c7 44 24 48 ff ff ff 	mov    DWORD PTR [rsp+0x48],0x7fffffff
   1807fabab:	7f 
   1807fabac:	4c 8b cb             	mov    r9,rbx
   1807fabaf:	4c 89 74 24 40       	mov    QWORD PTR [rsp+0x40],r14
   1807fabb4:	0f 28 d6             	movaps xmm2,xmm6
   1807fabb7:	44 89 74 24 38       	mov    DWORD PTR [rsp+0x38],r14d
   1807fabbc:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   1807fabc3:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   1807fabc7:	c7 44 24 30 0c 00 00 	mov    DWORD PTR [rsp+0x30],0xc
   1807fabce:	00 
   1807fabcf:	c7 44 24 28 40 00 00 	mov    DWORD PTR [rsp+0x28],0x40
   1807fabd6:	00 
   1807fabd7:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1807fabdc:	e8 7f af 44 00       	call   0x180c45b60
   1807fabe1:	48 8b 4f 18          	mov    rcx,QWORD PTR [rdi+0x18]
   1807fabe5:	48 8b 9f 98 4b 00 00 	mov    rbx,QWORD PTR [rdi+0x4b98]
   1807fabec:	4c 89 75 0f          	mov    QWORD PTR [rbp+0xf],r14
   1807fabf0:	4c 89 75 17          	mov    QWORD PTR [rbp+0x17],r14
   1807fabf4:	44 89 75 07          	mov    DWORD PTR [rbp+0x7],r14d
   1807fabf8:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   1807fabfc:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1807fac00:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1807fac03:	e8 18 37 21 00       	call   0x180a0e320
   1807fac08:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1807fac0c:	e8 af 43 a7 ff       	call   0x18026efc0
   1807fac11:	f3 0f 2c c8          	cvttss2si ecx,xmm0
   1807fac15:	b8 1f 85 eb 51       	mov    eax,0x51eb851f
   1807fac1a:	f7 e9                	imul   ecx
   1807fac1c:	c1 fa 05             	sar    edx,0x5
   1807fac1f:	8b c2                	mov    eax,edx
   1807fac21:	c1 e8 1f             	shr    eax,0x1f
   1807fac24:	03 d0                	add    edx,eax
   1807fac26:	6b c2 64             	imul   eax,edx,0x64
   1807fac29:	2b c8                	sub    ecx,eax
   1807fac2b:	3b 8b f4 00 00 00    	cmp    ecx,DWORD PTR [rbx+0xf4]
   1807fac31:	7d 59                	jge    0x1807fac8c
   1807fac33:	48 8b 5f 18          	mov    rbx,QWORD PTR [rdi+0x18]
   1807fac37:	48 8d 55 f7          	lea    rdx,[rbp-0x9]
   1807fac3b:	48 8b cb             	mov    rcx,rbx
   1807fac3e:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807fac41:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807fac47:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   1807fac4b:	48 8d 55 f7          	lea    rdx,[rbp-0x9]
   1807fac4f:	c7 44 24 48 ff ff ff 	mov    DWORD PTR [rsp+0x48],0x7fffffff
   1807fac56:	7f 
   1807fac57:	4c 8b cb             	mov    r9,rbx
   1807fac5a:	4c 89 74 24 40       	mov    QWORD PTR [rsp+0x40],r14
   1807fac5f:	0f 28 d6             	movaps xmm2,xmm6
   1807fac62:	44 89 74 24 38       	mov    DWORD PTR [rsp+0x38],r14d
   1807fac67:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   1807fac6e:	48 8d 45 07          	lea    rax,[rbp+0x7]
   1807fac72:	c7 44 24 30 0c 00 00 	mov    DWORD PTR [rsp+0x30],0xc
   1807fac79:	00 
   1807fac7a:	c7 44 24 28 00 40 00 	mov    DWORD PTR [rsp+0x28],0x4000
   1807fac81:	00 
   1807fac82:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1807fac87:	e8 d4 ae 44 00       	call   0x180c45b60
   1807fac8c:	44 39 75 1f          	cmp    DWORD PTR [rbp+0x1f],r14d
   1807fac90:	0f 8e d8 00 00 00    	jle    0x1807fad6e
   1807fac96:	48 8d 4d 1f          	lea    rcx,[rbp+0x1f]
   1807fac9a:	e8 f1 56 45 00       	call   0x180c50390
   1807fac9f:	48 8b 55 27          	mov    rdx,QWORD PTR [rbp+0x27]
   1807faca3:	48 63 45 1f          	movsxd rax,DWORD PTR [rbp+0x1f]
   1807faca7:	4c 8b c2             	mov    r8,rdx
   1807facaa:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   1807facae:	48 8d 1c 8a          	lea    rbx,[rdx+rcx*4]
   1807facb2:	48 3b d3             	cmp    rdx,rbx
   1807facb5:	0f 84 b7 00 00 00    	je     0x1807fad72
   1807facbb:	4c 8b 1d 8e 12 1d 03 	mov    r11,QWORD PTR [rip+0x31d128e]        # 0x1839cbf50
   1807facc2:	41 8b 08             	mov    ecx,DWORD PTR [r8]
   1807facc5:	83 f9 ff             	cmp    ecx,0xffffffff
   1807facc8:	74 3b                	je     0x1807fad05
   1807facca:	4d 85 db             	test   r11,r11
   1807faccd:	74 36                	je     0x1807fad05
   1807faccf:	83 f9 fe             	cmp    ecx,0xfffffffe
   1807facd2:	74 31                	je     0x1807fad05
   1807facd4:	44 8b c9             	mov    r9d,ecx
   1807facd7:	41 81 e1 ff 7f 00 00 	and    r9d,0x7fff
   1807facde:	41 8b c1             	mov    eax,r9d
   1807face1:	48 c1 e8 09          	shr    rax,0x9
   1807face5:	4d 8b 14 c3          	mov    r10,QWORD PTR [r11+rax*8]
   1807face9:	4d 85 d2             	test   r10,r10
   1807facec:	74 17                	je     0x1807fad05
   1807facee:	41 8b c1             	mov    eax,r9d
   1807facf1:	25 ff 01 00 00       	and    eax,0x1ff
   1807facf6:	4c 6b c8 70          	imul   r9,rax,0x70
   1807facfa:	4d 03 ca             	add    r9,r10
   1807facfd:	74 06                	je     0x1807fad05
   1807facff:	41 39 49 10          	cmp    DWORD PTR [r9+0x10],ecx
   1807fad03:	74 0b                	je     0x1807fad10
   1807fad05:	49 83 c0 0c          	add    r8,0xc
   1807fad09:	4c 3b c3             	cmp    r8,rbx
   1807fad0c:	75 b4                	jne    0x1807facc2
   1807fad0e:	eb 62                	jmp    0x1807fad72
   1807fad10:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   1807fad13:	4c 8b 45 0f          	mov    r8,QWORD PTR [rbp+0xf]
   1807fad17:	89 0e                	mov    DWORD PTR [rsi],ecx
   1807fad19:	44 89 75 07          	mov    DWORD PTR [rbp+0x7],r14d
   1807fad1d:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807fad22:	0f 85 9d 01 00 00    	jne    0x1807faec5
   1807fad28:	4d 85 c0             	test   r8,r8
   1807fad2b:	74 21                	je     0x1807fad4e
   1807fad2d:	48 8b 05 e4 87 1a 02 	mov    rax,QWORD PTR [rip+0x21a87e4]        # 0x1829a3518
   1807fad34:	49 8b d0             	mov    rdx,r8
   1807fad37:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807fad3a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807fad3d:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807fad40:	48 8b 55 27          	mov    rdx,QWORD PTR [rbp+0x27]
   1807fad44:	4d 8b c6             	mov    r8,r14
   1807fad47:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   1807fad4a:	4c 89 75 0f          	mov    QWORD PTR [rbp+0xf],r14
   1807fad4e:	44 89 75 17          	mov    DWORD PTR [rbp+0x17],r14d
   1807fad52:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807fad57:	0f 85 68 01 00 00    	jne    0x1807faec5
   1807fad5d:	4d 85 c0             	test   r8,r8
   1807fad60:	0f 84 5b 01 00 00    	je     0x1807faec1
   1807fad66:	49 8b d0             	mov    rdx,r8
   1807fad69:	e9 3b 01 00 00       	jmp    0x1807faea9
   1807fad6e:	48 8b 55 27          	mov    rdx,QWORD PTR [rbp+0x27]
   1807fad72:	44 39 75 07          	cmp    DWORD PTR [rbp+0x7],r14d
   1807fad76:	0f 8e dc 00 00 00    	jle    0x1807fae58
   1807fad7c:	48 8d 4d 07          	lea    rcx,[rbp+0x7]
   1807fad80:	e8 0b 56 45 00       	call   0x180c50390
   1807fad85:	4c 8b 4d 0f          	mov    r9,QWORD PTR [rbp+0xf]
   1807fad89:	48 63 45 07          	movsxd rax,DWORD PTR [rbp+0x7]
   1807fad8d:	49 8b d1             	mov    rdx,r9
   1807fad90:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   1807fad94:	49 8d 1c 89          	lea    rbx,[r9+rcx*4]
   1807fad98:	4c 3b cb             	cmp    r9,rbx
   1807fad9b:	74 52                	je     0x1807fadef
   1807fad9d:	4c 8b 1d ac 11 1d 03 	mov    r11,QWORD PTR [rip+0x31d11ac]        # 0x1839cbf50
   1807fada4:	8b 0a                	mov    ecx,DWORD PTR [rdx]
   1807fada6:	83 f9 ff             	cmp    ecx,0xffffffff
   1807fada9:	74 3b                	je     0x1807fade6
   1807fadab:	4d 85 db             	test   r11,r11
   1807fadae:	74 36                	je     0x1807fade6
   1807fadb0:	83 f9 fe             	cmp    ecx,0xfffffffe
   1807fadb3:	74 31                	je     0x1807fade6
   1807fadb5:	44 8b c1             	mov    r8d,ecx
   1807fadb8:	41 81 e0 ff 7f 00 00 	and    r8d,0x7fff
   1807fadbf:	41 8b c0             	mov    eax,r8d
   1807fadc2:	48 c1 e8 09          	shr    rax,0x9
   1807fadc6:	4d 8b 14 c3          	mov    r10,QWORD PTR [r11+rax*8]
   1807fadca:	4d 85 d2             	test   r10,r10
   1807fadcd:	74 17                	je     0x1807fade6
   1807fadcf:	41 8b c0             	mov    eax,r8d
   1807fadd2:	25 ff 01 00 00       	and    eax,0x1ff
   1807fadd7:	4c 6b c0 70          	imul   r8,rax,0x70
   1807faddb:	4d 03 c2             	add    r8,r10
   1807fadde:	74 06                	je     0x1807fade6
   1807fade0:	41 39 48 10          	cmp    DWORD PTR [r8+0x10],ecx
   1807fade4:	74 0f                	je     0x1807fadf5
   1807fade6:	48 83 c2 0c          	add    rdx,0xc
   1807fadea:	48 3b d3             	cmp    rdx,rbx
   1807faded:	75 b5                	jne    0x1807fada4
   1807fadef:	48 8b 55 27          	mov    rdx,QWORD PTR [rbp+0x27]
   1807fadf3:	eb 67                	jmp    0x1807fae5c
   1807fadf5:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   1807fadf8:	89 0e                	mov    DWORD PTR [rsi],ecx
   1807fadfa:	44 89 75 07          	mov    DWORD PTR [rbp+0x7],r14d
   1807fadfe:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807fae03:	75 4d                	jne    0x1807fae52
   1807fae05:	4d 85 c9             	test   r9,r9
   1807fae08:	74 1d                	je     0x1807fae27
   1807fae0a:	48 8b 05 07 87 1a 02 	mov    rax,QWORD PTR [rip+0x21a8707]        # 0x1829a3518
   1807fae11:	49 8b d1             	mov    rdx,r9
   1807fae14:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807fae17:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807fae1a:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807fae1d:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   1807fae20:	4d 8b ce             	mov    r9,r14
   1807fae23:	4c 89 75 0f          	mov    QWORD PTR [rbp+0xf],r14
   1807fae27:	44 89 75 17          	mov    DWORD PTR [rbp+0x17],r14d
   1807fae2b:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807fae30:	75 20                	jne    0x1807fae52
   1807fae32:	4d 85 c9             	test   r9,r9
   1807fae35:	74 17                	je     0x1807fae4e
   1807fae37:	48 8b 05 da 86 1a 02 	mov    rax,QWORD PTR [rip+0x21a86da]        # 0x1829a3518
   1807fae3e:	49 8b d1             	mov    rdx,r9
   1807fae41:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807fae44:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807fae47:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807fae4a:	4c 89 75 0f          	mov    QWORD PTR [rbp+0xf],r14
   1807fae4e:	44 89 75 17          	mov    DWORD PTR [rbp+0x17],r14d
   1807fae52:	48 8b 55 27          	mov    rdx,QWORD PTR [rbp+0x27]
   1807fae56:	eb 6d                	jmp    0x1807faec5
   1807fae58:	4c 8b 4d 0f          	mov    r9,QWORD PTR [rbp+0xf]
   1807fae5c:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   1807fae5f:	c7 06 ff ff ff ff    	mov    DWORD PTR [rsi],0xffffffff
   1807fae65:	44 89 75 07          	mov    DWORD PTR [rbp+0x7],r14d
   1807fae69:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807fae6e:	75 55                	jne    0x1807faec5
   1807fae70:	4d 85 c9             	test   r9,r9
   1807fae73:	74 21                	je     0x1807fae96
   1807fae75:	48 8b 05 9c 86 1a 02 	mov    rax,QWORD PTR [rip+0x21a869c]        # 0x1829a3518
   1807fae7c:	49 8b d1             	mov    rdx,r9
   1807fae7f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807fae82:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807fae85:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807fae88:	48 8b 55 27          	mov    rdx,QWORD PTR [rbp+0x27]
   1807fae8c:	4d 8b ce             	mov    r9,r14
   1807fae8f:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   1807fae92:	4c 89 75 0f          	mov    QWORD PTR [rbp+0xf],r14
   1807fae96:	44 89 75 17          	mov    DWORD PTR [rbp+0x17],r14d
   1807fae9a:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807fae9f:	75 24                	jne    0x1807faec5
   1807faea1:	4d 85 c9             	test   r9,r9
   1807faea4:	74 1b                	je     0x1807faec1
   1807faea6:	49 8b d1             	mov    rdx,r9
   1807faea9:	48 8b 05 68 86 1a 02 	mov    rax,QWORD PTR [rip+0x21a8668]        # 0x1829a3518
   1807faeb0:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807faeb3:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807faeb6:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807faeb9:	48 8b 55 27          	mov    rdx,QWORD PTR [rbp+0x27]
   1807faebd:	4c 89 75 0f          	mov    QWORD PTR [rbp+0xf],r14
   1807faec1:	44 89 75 17          	mov    DWORD PTR [rbp+0x17],r14d
   1807faec5:	8b 45 33             	mov    eax,DWORD PTR [rbp+0x33]
   1807faec8:	44 89 75 1f          	mov    DWORD PTR [rbp+0x1f],r14d
   1807faecc:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807faed1:	75 3f                	jne    0x1807faf12
   1807faed3:	48 85 d2             	test   rdx,rdx
   1807faed6:	74 1a                	je     0x1807faef2
   1807faed8:	48 8b 05 39 86 1a 02 	mov    rax,QWORD PTR [rip+0x21a8639]        # 0x1829a3518
   1807faedf:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807faee2:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807faee5:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807faee8:	8b 45 33             	mov    eax,DWORD PTR [rbp+0x33]
   1807faeeb:	49 8b d6             	mov    rdx,r14
   1807faeee:	48 89 55 27          	mov    QWORD PTR [rbp+0x27],rdx
   1807faef2:	44 89 75 2f          	mov    DWORD PTR [rbp+0x2f],r14d
   1807faef6:	a9 00 00 00 c0       	test   eax,0xc0000000
   1807faefb:	75 15                	jne    0x1807faf12
   1807faefd:	48 85 d2             	test   rdx,rdx
   1807faf00:	74 10                	je     0x1807faf12
   1807faf02:	48 8b 05 0f 86 1a 02 	mov    rax,QWORD PTR [rip+0x21a860f]        # 0x1829a3518
   1807faf09:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807faf0c:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807faf0f:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807faf12:	4c 8b b4 24 c8 00 00 	mov    r14,QWORD PTR [rsp+0xc8]
   1807faf19:	00 
   1807faf1a:	eb 06                	jmp    0x1807faf22

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807faf1c <.text+0x7f9f1c>:
   1807faf1c:	c7 06 ff ff ff ff    	mov    DWORD PTR [rsi],0xffffffff
   1807faf22:	48 8b 9c 24 d8 00 00 	mov    rbx,QWORD PTR [rsp+0xd8]
   1807faf29:	00 
   1807faf2a:	48 8b c6             	mov    rax,rsi
   1807faf2d:	0f 28 b4 24 90 00 00 	movaps xmm6,XMMWORD PTR [rsp+0x90]
   1807faf34:	00 
   1807faf35:	48 81 c4 a0 00 00 00 	add    rsp,0xa0
   1807faf3c:	5f                   	pop    rdi
   1807faf3d:	5e                   	pop    rsi
   1807faf3e:	5d                   	pop    rbp
   1807faf3f:	c3                   	ret
