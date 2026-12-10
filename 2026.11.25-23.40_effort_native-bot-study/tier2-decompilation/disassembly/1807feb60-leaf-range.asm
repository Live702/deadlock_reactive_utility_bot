
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807feb60 <.text+0x7fdb60>:
   1807feb60:	8b 51 08             	mov    edx,DWORD PTR [rcx+0x8]
   1807feb63:	33 c9                	xor    ecx,ecx
   1807feb65:	83 fa ff             	cmp    edx,0xffffffff
   1807feb68:	74 4c                	je     0x1807febb6
   1807feb6a:	4c 8b 05 df d3 1c 03 	mov    r8,QWORD PTR [rip+0x31cd3df]        # 0x1839cbf50
   1807feb71:	4d 85 c0             	test   r8,r8
   1807feb74:	74 40                	je     0x1807febb6
   1807feb76:	83 fa fe             	cmp    edx,0xfffffffe
   1807feb79:	74 30                	je     0x1807febab
   1807feb7b:	8b c2                	mov    eax,edx
   1807feb7d:	25 ff 7f 00 00       	and    eax,0x7fff
   1807feb82:	44 8b c8             	mov    r9d,eax
   1807feb85:	48 c1 e8 09          	shr    rax,0x9
   1807feb89:	4d 8b 14 c0          	mov    r10,QWORD PTR [r8+rax*8]
   1807feb8d:	4d 85 d2             	test   r10,r10
   1807feb90:	74 19                	je     0x1807febab
   1807feb92:	41 81 e1 ff 01 00 00 	and    r9d,0x1ff
   1807feb99:	49 6b c1 70          	imul   rax,r9,0x70
   1807feb9d:	49 03 c2             	add    rax,r10
   1807feba0:	74 09                	je     0x1807febab
   1807feba2:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   1807feba5:	48 0f 45 c1          	cmovne rax,rcx
   1807feba9:	eb 03                	jmp    0x1807febae
   1807febab:	48 8b c1             	mov    rax,rcx
   1807febae:	48 85 c0             	test   rax,rax
   1807febb1:	74 03                	je     0x1807febb6
   1807febb3:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807febb6:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807febb9:	48 ff a0 70 10 00 00 	rex.W jmp QWORD PTR [rax+0x1070]
