
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e25d96:
  e25d96:	55                   	push   rbp
  e25d97:	48 89 e5             	mov    rbp,rsp
  e25d9a:	41 57                	push   r15
  e25d9c:	41 56                	push   r14
  e25d9e:	41 55                	push   r13
  e25da0:	41 54                	push   r12
  e25da2:	53                   	push   rbx
  e25da3:	48 81 ec c8 00 00 00 	sub    rsp,0xc8
  e25daa:	48 89 bd 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rdi
  e25db1:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25db8:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e25dbc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25dbf:	48 83 c0 10          	add    rax,0x10
  e25dc3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25dc6:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e25dcd:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e25dd1:	be 1f 00 00 00       	mov    esi,0x1f
  e25dd6:	48 89 d7             	mov    rdi,rdx
  e25dd9:	ff d0                	call   rax
  e25ddb:	85 c0                	test   eax,eax
  e25ddd:	0f 95 c0             	setne  al
  e25de0:	84 c0                	test   al,al
  e25de2:	0f 85 ba 0e 00 00    	jne    e26ca2
  e25de8:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25def:	0f b6 40 18          	movzx  eax,BYTE PTR [rax+0x18]
  e25df3:	84 c0                	test   al,al
  e25df5:	0f 84 aa 0e 00 00    	je     e26ca5
  e25dfb:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25e02:	0f b6 40 19          	movzx  eax,BYTE PTR [rax+0x19]
  e25e06:	84 c0                	test   al,al
  e25e08:	0f 84 9a 0e 00 00    	je     e26ca8
  e25e0e:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25e15:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e25e18:	48 8b 05 a9 86 06 01 	mov    rax,QWORD PTR [rip+0x10686a9]        # 1e8e4c8
  e25e1f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e25e26:	89 d6                	mov    esi,edx
  e25e28:	48 89 c7             	mov    rdi,rax
  e25e2b:	e8 fe 55 69 ff       	call   4bb42e
  e25e30:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  e25e37:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  e25e3e:	00 
  e25e3f:	0f 84 66 0e 00 00    	je     e26cab
  e25e45:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25e4c:	8b 80 c8 00 00 00    	mov    eax,DWORD PTR [rax+0xc8]
  e25e52:	85 c0                	test   eax,eax
  e25e54:	7e 29                	jle    e25e7f
  e25e56:	48 8b 05 6b 86 06 01 	mov    rax,QWORD PTR [rip+0x106866b]        # 1e8e4c8
  e25e5d:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e25e60:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25e67:	8b 80 c8 00 00 00    	mov    eax,DWORD PTR [rax+0xc8]
  e25e6d:	8d 04 02             	lea    eax,[rdx+rax*1]
  e25e70:	89 c2                	mov    edx,eax
  e25e72:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25e79:	89 90 cc 00 00 00    	mov    DWORD PTR [rax+0xcc],edx
  e25e7f:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25e86:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e25e8a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25e8d:	48 83 c0 18          	add    rax,0x18
  e25e91:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25e94:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e25e9b:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e25e9f:	0f be d2             	movsx  edx,dl
  e25ea2:	48 8b 8d 38 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xc8]
  e25ea9:	48 8b 49 30          	mov    rcx,QWORD PTR [rcx+0x30]
  e25ead:	be 01 00 00 00       	mov    esi,0x1
  e25eb2:	48 89 cf             	mov    rdi,rcx
  e25eb5:	ff d0                	call   rax
  e25eb7:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  e25ebd:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  e25ec3:	25 3e 20 0e 00       	and    eax,0xe203e
  e25ec8:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  e25ece:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  e25ed4:	83 e0 04             	and    eax,0x4
  e25ed7:	85 c0                	test   eax,eax
  e25ed9:	74 0a                	je     e25ee5
  e25edb:	81 8d 58 ff ff ff 00 	or     DWORD PTR [rbp-0xa8],0x600
  e25ee2:	06 00 00 
  e25ee5:	48 c7 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],0x0
  e25eec:	00 00 00 00 
  e25ef0:	c7 85 70 ff ff ff 00 	mov    DWORD PTR [rbp-0x90],0x0
  e25ef7:	00 00 00 
  e25efa:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25f01:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e25f05:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25f08:	48 83 c0 18          	add    rax,0x18
  e25f0c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25f0f:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e25f16:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e25f1a:	0f be d2             	movsx  edx,dl
  e25f1d:	48 8b 8d 38 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xc8]
  e25f24:	48 8b 49 30          	mov    rcx,QWORD PTR [rcx+0x30]
  e25f28:	be 45 00 00 00       	mov    esi,0x45
  e25f2d:	48 89 cf             	mov    rdi,rcx
  e25f30:	ff d0                	call   rax
  e25f32:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  e25f38:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25f3f:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e25f43:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25f46:	48 83 c0 10          	add    rax,0x10
  e25f4a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25f4d:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e25f54:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e25f58:	be 04 00 00 00       	mov    esi,0x4
  e25f5d:	48 89 d7             	mov    rdi,rdx
  e25f60:	ff d0                	call   rax
  e25f62:	85 c0                	test   eax,eax
  e25f64:	0f 94 c0             	sete   al
  e25f67:	84 c0                	test   al,al
  e25f69:	74 7c                	je     e25fe7
  e25f6b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  e25f72:	48 05 c0 01 00 00    	add    rax,0x1c0
  e25f78:	be e5 00 00 00       	mov    esi,0xe5
  e25f7d:	48 89 c7             	mov    rdi,rax
  e25f80:	e8 b5 e8 6a ff       	call   4d483a
  e25f85:	85 c0                	test   eax,eax
  e25f87:	0f 9f c0             	setg   al
  e25f8a:	84 c0                	test   al,al
  e25f8c:	74 59                	je     e25fe7
  e25f8e:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  e25f95:	48 05 c0 01 00 00    	add    rax,0x1c0
  e25f9b:	be e5 00 00 00       	mov    esi,0xe5
  e25fa0:	48 89 c7             	mov    rdi,rax
  e25fa3:	e8 92 e8 6a ff       	call   4d483a
  e25fa8:	ba 64 00 00 00       	mov    edx,0x64
  e25fad:	89 d1                	mov    ecx,edx
  e25faf:	29 c1                	sub    ecx,eax
  e25fb1:	89 c8                	mov    eax,ecx
  e25fb3:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  e25fb9:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  e25fc0:	79 0a                	jns    e25fcc
  e25fc2:	c7 85 74 ff ff ff 00 	mov    DWORD PTR [rbp-0x8c],0x0
  e25fc9:	00 00 00 
  e25fcc:	83 bd 74 ff ff ff 63 	cmp    DWORD PTR [rbp-0x8c],0x63
  e25fd3:	7f 07                	jg     e25fdc
  e25fd5:	b8 02 00 00 00       	mov    eax,0x2
  e25fda:	eb 05                	jmp    e25fe1
  e25fdc:	b8 00 00 00 00       	mov    eax,0x0
  e25fe1:	01 85 70 ff ff ff    	add    DWORD PTR [rbp-0x90],eax
  e25fe7:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e25fee:	0f b6 40 18          	movzx  eax,BYTE PTR [rax+0x18]
  e25ff2:	0f b6 c0             	movzx  eax,al
  e25ff5:	f7 d8                	neg    eax
  e25ff7:	89 c2                	mov    edx,eax
  e25ff9:	c1 ea 1f             	shr    edx,0x1f
  e25ffc:	8d 04 02             	lea    eax,[rdx+rax*1]
  e25fff:	d1 f8                	sar    eax,1
  e26001:	2b 85 70 ff ff ff    	sub    eax,DWORD PTR [rbp-0x90]
  e26007:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  e2600d:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26014:	0f b6 40 18          	movzx  eax,BYTE PTR [rax+0x18]
  e26018:	0f b6 d0             	movzx  edx,al
  e2601b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26022:	0f b6 40 18          	movzx  eax,BYTE PTR [rax+0x18]
  e26026:	0f b6 c0             	movzx  eax,al
  e26029:	83 e0 01             	and    eax,0x1
  e2602c:	8d 04 02             	lea    eax,[rdx+rax*1]
  e2602f:	89 c2                	mov    edx,eax
  e26031:	c1 ea 1f             	shr    edx,0x1f
  e26034:	8d 04 02             	lea    eax,[rdx+rax*1]
  e26037:	d1 f8                	sar    eax,1
  e26039:	03 85 70 ff ff ff    	add    eax,DWORD PTR [rbp-0x90]
  e2603f:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  e26045:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2604c:	0f b6 40 19          	movzx  eax,BYTE PTR [rax+0x19]
  e26050:	0f b6 c0             	movzx  eax,al
  e26053:	f7 d8                	neg    eax
  e26055:	89 c2                	mov    edx,eax
  e26057:	c1 ea 1f             	shr    edx,0x1f
  e2605a:	8d 04 02             	lea    eax,[rdx+rax*1]
  e2605d:	d1 f8                	sar    eax,1
  e2605f:	2b 85 70 ff ff ff    	sub    eax,DWORD PTR [rbp-0x90]
  e26065:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
  e26068:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2606f:	0f b6 40 19          	movzx  eax,BYTE PTR [rax+0x19]
  e26073:	0f b6 d0             	movzx  edx,al
  e26076:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2607d:	0f b6 40 19          	movzx  eax,BYTE PTR [rax+0x19]
  e26081:	0f b6 c0             	movzx  eax,al
  e26084:	83 e0 01             	and    eax,0x1
  e26087:	8d 04 02             	lea    eax,[rdx+rax*1]
  e2608a:	89 c2                	mov    edx,eax
  e2608c:	c1 ea 1f             	shr    edx,0x1f
  e2608f:	8d 04 02             	lea    eax,[rdx+rax*1]
  e26092:	d1 f8                	sar    eax,1
  e26094:	03 85 70 ff ff ff    	add    eax,DWORD PTR [rbp-0x90]
  e2609a:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  e2609d:	c7 45 88 00 00 00 00 	mov    DWORD PTR [rbp-0x78],0x0
  e260a4:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e260ab:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e260ae:	89 c6                	mov    esi,eax
  e260b0:	48 8b 05 49 35 06 01 	mov    rax,QWORD PTR [rip+0x1063549]        # 1e89600
  e260b7:	48 89 c7             	mov    rdi,rax
  e260ba:	e8 61 59 87 ff       	call   69ba20
  e260bf:	8b 40 58             	mov    eax,DWORD PTR [rax+0x58]
  e260c2:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  e260c5:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  e260c9:	0f 84 65 0a 00 00    	je     e26b34
  e260cf:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  e260d5:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  e260d8:	e9 40 0a 00 00       	jmp    e26b1d
  e260dd:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  e260e0:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  e260e3:	e9 1d 0a 00 00       	jmp    e26b05
  e260e8:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e260ef:	8b 80 b4 00 00 00    	mov    eax,DWORD PTR [rax+0xb4]
  e260f5:	85 c0                	test   eax,eax
  e260f7:	0f 8f f7 02 00 00    	jg     e263f4
  e260fd:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26104:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e2610a:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  e26110:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26117:	8b 80 94 00 00 00    	mov    eax,DWORD PTR [rax+0x94]
  e2611d:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  e26123:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2612a:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  e26130:	89 85 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],eax
  e26136:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  e26139:	01 85 60 ff ff ff    	add    DWORD PTR [rbp-0xa0],eax
  e2613f:	eb 4b                	jmp    e2618c
  e26141:	48 8b 05 20 7e 06 01 	mov    rax,QWORD PTR [rip+0x1067e20]        # 1e8df68
  e26148:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e2614b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26152:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26155:	48 98                	cdqe
  e26157:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e2615e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26162:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e26166:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  e2616c:	48 98                	cdqe
  e2616e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e26175:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26179:	8b 80 30 01 00 00    	mov    eax,DWORD PTR [rax+0x130]
  e2617f:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  e26185:	83 85 60 ff ff ff 10 	add    DWORD PTR [rbp-0xa0],0x10
  e2618c:	83 bd 60 ff ff ff 00 	cmp    DWORD PTR [rbp-0xa0],0x0
  e26193:	79 10                	jns    e261a5
  e26195:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e2619c:	78 07                	js     e261a5
  e2619e:	b8 01 00 00 00       	mov    eax,0x1
  e261a3:	eb 05                	jmp    e261aa
  e261a5:	b8 00 00 00 00       	mov    eax,0x0
  e261aa:	84 c0                	test   al,al
  e261ac:	75 93                	jne    e26141
  e261ae:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e261b5:	79 50                	jns    e26207
  e261b7:	e9 45 09 00 00       	jmp    e26b01
  e261bc:	48 8b 05 a5 7d 06 01 	mov    rax,QWORD PTR [rip+0x1067da5]        # 1e8df68
  e261c3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e261c6:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e261cd:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e261d0:	48 98                	cdqe
  e261d2:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e261d9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e261dd:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e261e1:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  e261e7:	48 98                	cdqe
  e261e9:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e261f0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e261f4:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  e261fa:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  e26200:	83 ad 60 ff ff ff 10 	sub    DWORD PTR [rbp-0xa0],0x10
  e26207:	83 bd 60 ff ff ff 0f 	cmp    DWORD PTR [rbp-0xa0],0xf
  e2620e:	7e 10                	jle    e26220
  e26210:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e26217:	78 07                	js     e26220
  e26219:	b8 01 00 00 00       	mov    eax,0x1
  e2621e:	eb 05                	jmp    e26225
  e26220:	b8 00 00 00 00       	mov    eax,0x0
  e26225:	84 c0                	test   al,al
  e26227:	75 93                	jne    e261bc
  e26229:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e26230:	0f 88 b5 08 00 00    	js     e26aeb
  e26236:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  e26239:	01 85 64 ff ff ff    	add    DWORD PTR [rbp-0x9c],eax
  e2623f:	eb 4b                	jmp    e2628c
  e26241:	48 8b 05 20 7d 06 01 	mov    rax,QWORD PTR [rip+0x1067d20]        # 1e8df68
  e26248:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e2624b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26252:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26255:	48 98                	cdqe
  e26257:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e2625e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26262:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e26266:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  e2626c:	48 98                	cdqe
  e2626e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e26275:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26279:	8b 80 38 01 00 00    	mov    eax,DWORD PTR [rax+0x138]
  e2627f:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  e26285:	83 85 64 ff ff ff 20 	add    DWORD PTR [rbp-0x9c],0x20
  e2628c:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  e26293:	79 10                	jns    e262a5
  e26295:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e2629c:	78 07                	js     e262a5
  e2629e:	b8 01 00 00 00       	mov    eax,0x1
  e262a3:	eb 05                	jmp    e262aa
  e262a5:	b8 00 00 00 00       	mov    eax,0x0
  e262aa:	84 c0                	test   al,al
  e262ac:	75 93                	jne    e26241
  e262ae:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e262b5:	79 50                	jns    e26307
  e262b7:	e9 45 08 00 00       	jmp    e26b01
  e262bc:	48 8b 05 a5 7c 06 01 	mov    rax,QWORD PTR [rip+0x1067ca5]        # 1e8df68
  e262c3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e262c6:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e262cd:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e262d0:	48 98                	cdqe
  e262d2:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e262d9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e262dd:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e262e1:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  e262e7:	48 98                	cdqe
  e262e9:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e262f0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e262f4:	8b 80 28 01 00 00    	mov    eax,DWORD PTR [rax+0x128]
  e262fa:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  e26300:	83 ad 64 ff ff ff 20 	sub    DWORD PTR [rbp-0x9c],0x20
  e26307:	83 bd 64 ff ff ff 1f 	cmp    DWORD PTR [rbp-0x9c],0x1f
  e2630e:	7e 10                	jle    e26320
  e26310:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e26317:	78 07                	js     e26320
  e26319:	b8 01 00 00 00       	mov    eax,0x1
  e2631e:	eb 05                	jmp    e26325
  e26320:	b8 00 00 00 00       	mov    eax,0x0
  e26325:	84 c0                	test   al,al
  e26327:	75 93                	jne    e262bc
  e26329:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  e26330:	0f 88 b8 07 00 00    	js     e26aee
  e26336:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  e2633d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e26343:	83 f8 04             	cmp    eax,0x4
  e26346:	0f 95 c0             	setne  al
  e26349:	0f b6 d8             	movzx  ebx,al
  e2634c:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  e26352:	83 e0 10             	and    eax,0x10
  e26355:	85 c0                	test   eax,eax
  e26357:	75 0d                	jne    e26366
  e26359:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  e2635f:	83 e0 20             	and    eax,0x20
  e26362:	85 c0                	test   eax,eax
  e26364:	74 07                	je     e2636d
  e26366:	b8 01 00 00 00       	mov    eax,0x1
  e2636b:	eb 05                	jmp    e26372
  e2636d:	b8 00 00 00 00       	mov    eax,0x0
  e26372:	44 0f b6 c0          	movzx  r8d,al
  e26376:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2637d:	8b 48 4c             	mov    ecx,DWORD PTR [rax+0x4c]
  e26380:	48 8b 05 e1 7b 06 01 	mov    rax,QWORD PTR [rip+0x1067be1]        # 1e8df68
  e26387:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e2638a:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26391:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26394:	48 98                	cdqe
  e26396:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e2639d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e263a1:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e263a5:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  e263ab:	48 98                	cdqe
  e263ad:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e263b4:	48 8d 3c 02          	lea    rdi,[rdx+rax*1]
  e263b8:	8b b5 58 ff ff ff    	mov    esi,DWORD PTR [rbp-0xa8]
  e263be:	8b 95 64 ff ff ff    	mov    edx,DWORD PTR [rbp-0x9c]
  e263c4:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  e263ca:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  e263d1:	00 00 
  e263d3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e263da:	00 
  e263db:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  e263de:	45 89 c1             	mov    r9d,r8d
  e263e1:	41 89 f0             	mov    r8d,esi
  e263e4:	89 c6                	mov    esi,eax
  e263e6:	e8 bf be 8a ff       	call   6d22aa
  e263eb:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  e263f2:	eb 2c                	jmp    e26420
  e263f4:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e263fb:	8b 90 b4 00 00 00    	mov    edx,DWORD PTR [rax+0xb4]
  e26401:	48 8b 05 c0 80 06 01 	mov    rax,QWORD PTR [rip+0x10680c0]        # 1e8e4c8
  e26408:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e2640f:	89 d6                	mov    esi,edx
  e26411:	48 89 c7             	mov    rdi,rax
  e26414:	e8 15 50 69 ff       	call   4bb42e
  e26419:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  e26420:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  e26427:	00 
  e26428:	0f 84 d3 06 00 00    	je     e26b01
  e2642e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26435:	be 0f 00 00 00       	mov    esi,0xf
  e2643a:	48 89 c7             	mov    rdi,rax
  e2643d:	e8 c4 e4 6a ff       	call   4d4906
  e26442:	85 c0                	test   eax,eax
  e26444:	0f 95 c0             	setne  al
  e26447:	84 c0                	test   al,al
  e26449:	0f 85 a2 06 00 00    	jne    e26af1
  e2644f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26456:	48 05 c0 01 00 00    	add    rax,0x1c0
  e2645c:	be c1 00 00 00       	mov    esi,0xc1
  e26461:	48 89 c7             	mov    rdi,rax
  e26464:	e8 d1 e3 6a ff       	call   4d483a
  e26469:	83 e0 04             	and    eax,0x4
  e2646c:	85 c0                	test   eax,eax
  e2646e:	0f 95 c0             	setne  al
  e26471:	84 c0                	test   al,al
  e26473:	0f 85 7b 06 00 00    	jne    e26af4
  e26479:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26480:	48 05 c0 01 00 00    	add    rax,0x1c0
  e26486:	be c2 00 00 00       	mov    esi,0xc2
  e2648b:	48 89 c7             	mov    rdi,rax
  e2648e:	e8 a7 e3 6a ff       	call   4d483a
  e26493:	83 e0 01             	and    eax,0x1
  e26496:	84 c0                	test   al,al
  e26498:	0f 84 ad 00 00 00    	je     e2654b
  e2649e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e264a5:	48 89 c7             	mov    rdi,rax
  e264a8:	e8 4b 10 7b ff       	call   5d74f8
  e264ad:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  e264b1:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  e264b6:	74 28                	je     e264e0
  e264b8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e264bc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e264bf:	48 83 c0 10          	add    rax,0x10
  e264c3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e264c6:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  e264ca:	be 04 00 00 00       	mov    esi,0x4
  e264cf:	48 89 d7             	mov    rdi,rdx
  e264d2:	ff d0                	call   rax
  e264d4:	83 f8 0d             	cmp    eax,0xd
  e264d7:	75 07                	jne    e264e0
  e264d9:	b8 01 00 00 00       	mov    eax,0x1
  e264de:	eb 05                	jmp    e264e5
  e264e0:	b8 00 00 00 00       	mov    eax,0x0
  e264e5:	84 c0                	test   al,al
  e264e7:	74 62                	je     e2654b
  e264e9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e264f0:	48 89 c7             	mov    rdi,rax
  e264f3:	e8 54 02 7f ff       	call   61674c
  e264f8:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  e264fb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e264ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26502:	48 83 c0 18          	add    rax,0x18
  e26506:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26509:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  e2650c:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  e26510:	be 42 00 00 00       	mov    esi,0x42
  e26515:	48 89 cf             	mov    rdi,rcx
  e26518:	ff d0                	call   rax
  e2651a:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  e2651d:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  e26521:	7e 14                	jle    e26537
  e26523:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e2652a:	48 89 c7             	mov    rdi,rax
  e2652d:	e8 84 02 7f ff       	call   6167b6
  e26532:	3b 45 a4             	cmp    eax,DWORD PTR [rbp-0x5c]
  e26535:	7d 07                	jge    e2653e
  e26537:	b8 01 00 00 00       	mov    eax,0x1
  e2653c:	eb 05                	jmp    e26543
  e2653e:	b8 00 00 00 00       	mov    eax,0x0
  e26543:	84 c0                	test   al,al
  e26545:	0f 85 ac 05 00 00    	jne    e26af7
  e2654b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26552:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e26556:	48 89 c3             	mov    rbx,rax
  e26559:	e8 ef 4a 69 ff       	call   4bb04d
  e2655e:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  e26565:	48 89 de             	mov    rsi,rbx
  e26568:	48 89 c7             	mov    rdi,rax
  e2656b:	e8 fa cd ea ff       	call   cd336a
  e26570:	83 f0 01             	xor    eax,0x1
  e26573:	84 c0                	test   al,al
  e26575:	0f 85 7f 05 00 00    	jne    e26afa
  e2657b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26582:	48 89 c7             	mov    rdi,rax
  e26585:	e8 32 e3 6a ff       	call   4d48bc
  e2658a:	89 c1                	mov    ecx,eax
  e2658c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26593:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e26597:	0f be d0             	movsx  edx,al
  e2659a:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e265a1:	8b 58 4c             	mov    ebx,DWORD PTR [rax+0x4c]
  e265a4:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e265ab:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e265af:	89 de                	mov    esi,ebx
  e265b1:	48 89 c7             	mov    rdi,rax
  e265b4:	e8 93 80 87 ff       	call   69e64c
  e265b9:	85 c0                	test   eax,eax
  e265bb:	0f 94 c0             	sete   al
  e265be:	84 c0                	test   al,al
  e265c0:	0f 85 37 05 00 00    	jne    e26afd
  e265c6:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e265cd:	8b 80 c8 00 00 00    	mov    eax,DWORD PTR [rax+0xc8]
  e265d3:	83 f8 ff             	cmp    eax,0xffffffff
  e265d6:	75 59                	jne    e26631
  e265d8:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  e265df:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  e265e6:	eb 31                	jmp    e26619
  e265e8:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e265ef:	48 89 c7             	mov    rdi,rax
  e265f2:	e8 d3 38 69 ff       	call   4b9eca
  e265f7:	8b 4d a8             	mov    ecx,DWORD PTR [rbp-0x58]
  e265fa:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e26601:	48 63 c9             	movsxd rcx,ecx
  e26604:	48 83 c1 30          	add    rcx,0x30
  e26608:	8b 54 8a 10          	mov    edx,DWORD PTR [rdx+rcx*4+0x10]
  e2660c:	39 d0                	cmp    eax,edx
  e2660e:	0f 94 c0             	sete   al
  e26611:	84 c0                	test   al,al
  e26613:	75 11                	jne    e26626
  e26615:	83 45 a8 01          	add    DWORD PTR [rbp-0x58],0x1
  e26619:	83 7d a8 04          	cmp    DWORD PTR [rbp-0x58],0x4
  e2661d:	0f 9e c0             	setle  al
  e26620:	84 c0                	test   al,al
  e26622:	75 c4                	jne    e265e8
  e26624:	eb 01                	jmp    e26627
  e26626:	90                   	nop
  e26627:	83 7d a8 04          	cmp    DWORD PTR [rbp-0x58],0x4
  e2662b:	0f 8e cf 04 00 00    	jle    e26b00
  e26631:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  e26638:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  e2663f:	48 81 c2 f8 0e 00 00 	add    rdx,0xef8
  e26646:	48 89 c6             	mov    rsi,rax
  e26649:	48 89 d7             	mov    rdi,rdx
  e2664c:	e8 2d 54 76 ff       	call   58ba7e
  e26651:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26658:	0f b6 50 48          	movzx  edx,BYTE PTR [rax+0x48]
  e2665c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26663:	88 90 95 00 00 00    	mov    BYTE PTR [rax+0x95],dl
  e26669:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26670:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  e26676:	83 f8 64             	cmp    eax,0x64
  e26679:	7e 13                	jle    e2668e
  e2667b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26682:	c7 80 e8 00 00 00 64 	mov    DWORD PTR [rax+0xe8],0x64
  e26689:	00 00 00 
  e2668c:	eb 22                	jmp    e266b0
  e2668e:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26695:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  e2669b:	85 c0                	test   eax,eax
  e2669d:	79 11                	jns    e266b0
  e2669f:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e266a6:	c7 80 e8 00 00 00 00 	mov    DWORD PTR [rax+0xe8],0x0
  e266ad:	00 00 00 
  e266b0:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e266b7:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  e266bd:	85 c0                	test   eax,eax
  e266bf:	79 11                	jns    e266d2
  e266c1:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e266c8:	c7 80 ec 00 00 00 00 	mov    DWORD PTR [rax+0xec],0x0
  e266cf:	00 00 00 
  e266d2:	83 bd 74 ff ff ff 64 	cmp    DWORD PTR [rbp-0x8c],0x64
  e266d9:	7e 0c                	jle    e266e7
  e266db:	c7 85 74 ff ff ff 64 	mov    DWORD PTR [rbp-0x8c],0x64
  e266e2:	00 00 00 
  e266e5:	eb 13                	jmp    e266fa
  e266e7:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  e266ee:	79 0a                	jns    e266fa
  e266f0:	c7 85 74 ff ff ff 00 	mov    DWORD PTR [rbp-0x8c],0x0
  e266f7:	00 00 00 
  e266fa:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26701:	0f b6 40 6c          	movzx  eax,BYTE PTR [rax+0x6c]
  e26705:	84 c0                	test   al,al
  e26707:	0f 84 a1 01 00 00    	je     e268ae
  e2670d:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26714:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  e26717:	85 c0                	test   eax,eax
  e26719:	0f 8e bf 00 00 00    	jle    e267de
  e2671f:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26726:	44 8b b8 ec 00 00 00 	mov    r15d,DWORD PTR [rax+0xec]
  e2672d:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26734:	44 8b 70 70          	mov    r14d,DWORD PTR [rax+0x70]
  e26738:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2673f:	0f b6 80 84 00 00 00 	movzx  eax,BYTE PTR [rax+0x84]
  e26746:	44 0f b6 e8          	movzx  r13d,al
  e2674a:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26751:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  e26757:	89 85 34 ff ff ff    	mov    DWORD PTR [rbp-0xcc],eax
  e2675d:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26764:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e26768:	44 0f be e0          	movsx  r12d,al
  e2676c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26773:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e26777:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2677a:	48 83 c0 10          	add    rax,0x10
  e2677e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26781:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e26788:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e2678c:	be 00 00 00 00       	mov    esi,0x0
  e26791:	48 89 d7             	mov    rdi,rdx
  e26794:	ff d0                	call   rax
  e26796:	89 c2                	mov    edx,eax
  e26798:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2679f:	8b 58 4c             	mov    ebx,DWORD PTR [rax+0x4c]
  e267a2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e267a9:	44 89 7c 24 18       	mov    DWORD PTR [rsp+0x18],r15d
  e267ae:	44 89 74 24 10       	mov    DWORD PTR [rsp+0x10],r14d
  e267b3:	c7 44 24 08 3b 00 00 	mov    DWORD PTR [rsp+0x8],0x3b
  e267ba:	00 
  e267bb:	44 89 2c 24          	mov    DWORD PTR [rsp],r13d
  e267bf:	44 8b 8d 34 ff ff ff 	mov    r9d,DWORD PTR [rbp-0xcc]
  e267c6:	41 b8 00 00 00 00    	mov    r8d,0x0
  e267cc:	44 89 e1             	mov    ecx,r12d
  e267cf:	89 de                	mov    esi,ebx
  e267d1:	48 89 c7             	mov    rdi,rax
  e267d4:	e8 ab dc 78 ff       	call   5b4484
  e267d9:	e9 a9 00 00 00       	jmp    e26887
  e267de:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e267e5:	44 8b b0 ec 00 00 00 	mov    r14d,DWORD PTR [rax+0xec]
  e267ec:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e267f3:	0f b6 80 84 00 00 00 	movzx  eax,BYTE PTR [rax+0x84]
  e267fa:	44 0f b6 e8          	movzx  r13d,al
  e267fe:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26805:	44 8b b8 e8 00 00 00 	mov    r15d,DWORD PTR [rax+0xe8]
  e2680c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26813:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e26817:	44 0f be e0          	movsx  r12d,al
  e2681b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26822:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e26826:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26829:	48 83 c0 10          	add    rax,0x10
  e2682d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26830:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e26837:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e2683b:	be 00 00 00 00       	mov    esi,0x0
  e26840:	48 89 d7             	mov    rdi,rdx
  e26843:	ff d0                	call   rax
  e26845:	89 c2                	mov    edx,eax
  e26847:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2684e:	8b 58 4c             	mov    ebx,DWORD PTR [rax+0x4c]
  e26851:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26858:	44 89 74 24 18       	mov    DWORD PTR [rsp+0x18],r14d
  e2685d:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e26864:	00 
  e26865:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e2686c:	00 
  e2686d:	44 89 2c 24          	mov    DWORD PTR [rsp],r13d
  e26871:	45 89 f9             	mov    r9d,r15d
  e26874:	41 b8 00 00 00 00    	mov    r8d,0x0
  e2687a:	44 89 e1             	mov    ecx,r12d
  e2687d:	89 de                	mov    esi,ebx
  e2687f:	48 89 c7             	mov    rdi,rax
  e26882:	e8 fd db 78 ff       	call   5b4484
  e26887:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2688e:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  e26894:	89 c2                	mov    edx,eax
  e26896:	03 95 74 ff ff ff    	add    edx,DWORD PTR [rbp-0x8c]
  e2689c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e268a3:	89 90 e8 00 00 00    	mov    DWORD PTR [rax+0xe8],edx
  e268a9:	e9 b0 01 00 00       	jmp    e26a5e
  e268ae:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e268b5:	8b 98 e8 00 00 00    	mov    ebx,DWORD PTR [rax+0xe8]
  e268bb:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  e268be:	c1 f8 1f             	sar    eax,0x1f
  e268c1:	89 c2                	mov    edx,eax
  e268c3:	33 55 90             	xor    edx,DWORD PTR [rbp-0x70]
  e268c6:	29 c2                	sub    edx,eax
  e268c8:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  e268cb:	89 c1                	mov    ecx,eax
  e268cd:	c1 f9 1f             	sar    ecx,0x1f
  e268d0:	89 c8                	mov    eax,ecx
  e268d2:	33 45 94             	xor    eax,DWORD PTR [rbp-0x6c]
  e268d5:	29 c8                	sub    eax,ecx
  e268d7:	8d 04 02             	lea    eax,[rdx+rax*1]
  e268da:	0f af 85 74 ff ff ff 	imul   eax,DWORD PTR [rbp-0x8c]
  e268e1:	8d 04 03             	lea    eax,[rbx+rax*1]
  e268e4:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  e268e7:	83 7d ac 64          	cmp    DWORD PTR [rbp-0x54],0x64
  e268eb:	7e 09                	jle    e268f6
  e268ed:	c7 45 ac 64 00 00 00 	mov    DWORD PTR [rbp-0x54],0x64
  e268f4:	eb 0d                	jmp    e26903
  e268f6:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  e268fa:	79 07                	jns    e26903
  e268fc:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  e26903:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2690a:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  e2690d:	85 c0                	test   eax,eax
  e2690f:	0f 8e ab 00 00 00    	jle    e269c0
  e26915:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2691c:	44 8b b8 ec 00 00 00 	mov    r15d,DWORD PTR [rax+0xec]
  e26923:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e2692a:	44 8b 70 70          	mov    r14d,DWORD PTR [rax+0x70]
  e2692e:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26935:	0f b6 80 84 00 00 00 	movzx  eax,BYTE PTR [rax+0x84]
  e2693c:	44 0f b6 e8          	movzx  r13d,al
  e26940:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26947:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e2694b:	44 0f be e0          	movsx  r12d,al
  e2694f:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26956:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e2695a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2695d:	48 83 c0 10          	add    rax,0x10
  e26961:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26964:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e2696b:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e2696f:	be 00 00 00 00       	mov    esi,0x0
  e26974:	48 89 d7             	mov    rdi,rdx
  e26977:	ff d0                	call   rax
  e26979:	89 c2                	mov    edx,eax
  e2697b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26982:	8b 58 4c             	mov    ebx,DWORD PTR [rax+0x4c]
  e26985:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  e26988:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e2698f:	44 89 7c 24 18       	mov    DWORD PTR [rsp+0x18],r15d
  e26994:	44 89 74 24 10       	mov    DWORD PTR [rsp+0x10],r14d
  e26999:	c7 44 24 08 3b 00 00 	mov    DWORD PTR [rsp+0x8],0x3b
  e269a0:	00 
  e269a1:	44 89 2c 24          	mov    DWORD PTR [rsp],r13d
  e269a5:	41 89 c9             	mov    r9d,ecx
  e269a8:	41 b8 00 00 00 00    	mov    r8d,0x0
  e269ae:	44 89 e1             	mov    ecx,r12d
  e269b1:	89 de                	mov    esi,ebx
  e269b3:	48 89 c7             	mov    rdi,rax
  e269b6:	e8 c9 da 78 ff       	call   5b4484
  e269bb:	e9 9e 00 00 00       	jmp    e26a5e
  e269c0:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e269c7:	44 8b b0 ec 00 00 00 	mov    r14d,DWORD PTR [rax+0xec]
  e269ce:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e269d5:	0f b6 80 84 00 00 00 	movzx  eax,BYTE PTR [rax+0x84]
  e269dc:	44 0f b6 e8          	movzx  r13d,al
  e269e0:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e269e7:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e269eb:	44 0f be e0          	movsx  r12d,al
  e269ef:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e269f6:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e269fa:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e269fd:	48 83 c0 10          	add    rax,0x10
  e26a01:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26a04:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e26a0b:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e26a0f:	be 00 00 00 00       	mov    esi,0x0
  e26a14:	48 89 d7             	mov    rdi,rdx
  e26a17:	ff d0                	call   rax
  e26a19:	89 c2                	mov    edx,eax
  e26a1b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26a22:	8b 58 4c             	mov    ebx,DWORD PTR [rax+0x4c]
  e26a25:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  e26a28:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26a2f:	44 89 74 24 18       	mov    DWORD PTR [rsp+0x18],r14d
  e26a34:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e26a3b:	00 
  e26a3c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e26a43:	00 
  e26a44:	44 89 2c 24          	mov    DWORD PTR [rsp],r13d
  e26a48:	41 89 c9             	mov    r9d,ecx
  e26a4b:	41 b8 00 00 00 00    	mov    r8d,0x0
  e26a51:	44 89 e1             	mov    ecx,r12d
  e26a54:	89 de                	mov    esi,ebx
  e26a56:	48 89 c7             	mov    rdi,rax
  e26a59:	e8 26 da 78 ff       	call   5b4484
  e26a5e:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26a65:	8b 98 e4 00 00 00    	mov    ebx,DWORD PTR [rax+0xe4]
  e26a6b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e26a72:	48 89 c7             	mov    rdi,rax
  e26a75:	e8 50 34 69 ff       	call   4b9eca
  e26a7a:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  e26a81:	48 63 cb             	movsxd rcx,ebx
  e26a84:	48 83 c1 30          	add    rcx,0x30
  e26a88:	89 44 8a 10          	mov    DWORD PTR [rdx+rcx*4+0x10],eax
  e26a8c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26a93:	8b 80 e4 00 00 00    	mov    eax,DWORD PTR [rax+0xe4]
  e26a99:	8d 48 01             	lea    ecx,[rax+0x1]
  e26a9c:	ba 67 66 66 66       	mov    edx,0x66666667
  e26aa1:	89 c8                	mov    eax,ecx
  e26aa3:	f7 ea                	imul   edx
  e26aa5:	d1 fa                	sar    edx,1
  e26aa7:	89 c8                	mov    eax,ecx
  e26aa9:	c1 f8 1f             	sar    eax,0x1f
  e26aac:	29 c2                	sub    edx,eax
  e26aae:	89 d0                	mov    eax,edx
  e26ab0:	c1 e0 02             	shl    eax,0x2
  e26ab3:	01 d0                	add    eax,edx
  e26ab5:	89 ca                	mov    edx,ecx
  e26ab7:	29 c2                	sub    edx,eax
  e26ab9:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26ac0:	89 90 e4 00 00 00    	mov    DWORD PTR [rax+0xe4],edx
  e26ac6:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  e26aca:	7e 0c                	jle    e26ad8
  e26acc:	83 45 88 01          	add    DWORD PTR [rbp-0x78],0x1
  e26ad0:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  e26ad3:	3b 45 8c             	cmp    eax,DWORD PTR [rbp-0x74]
  e26ad6:	7d 5b                	jge    e26b33
  e26ad8:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26adf:	8b 80 b4 00 00 00    	mov    eax,DWORD PTR [rax+0xb4]
  e26ae5:	85 c0                	test   eax,eax
  e26ae7:	7f 2f                	jg     e26b18
  e26ae9:	eb 16                	jmp    e26b01
  e26aeb:	90                   	nop
  e26aec:	eb 13                	jmp    e26b01
  e26aee:	90                   	nop
  e26aef:	eb 10                	jmp    e26b01
  e26af1:	90                   	nop
  e26af2:	eb 0d                	jmp    e26b01
  e26af4:	90                   	nop
  e26af5:	eb 0a                	jmp    e26b01
  e26af7:	90                   	nop
  e26af8:	eb 07                	jmp    e26b01
  e26afa:	90                   	nop
  e26afb:	eb 04                	jmp    e26b01
  e26afd:	90                   	nop
  e26afe:	eb 01                	jmp    e26b01
  e26b00:	90                   	nop
  e26b01:	83 45 94 01          	add    DWORD PTR [rbp-0x6c],0x1
  e26b05:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  e26b08:	3b 45 84             	cmp    eax,DWORD PTR [rbp-0x7c]
  e26b0b:	0f 9c c0             	setl   al
  e26b0e:	84 c0                	test   al,al
  e26b10:	0f 85 d2 f5 ff ff    	jne    e260e8
  e26b16:	eb 01                	jmp    e26b19
  e26b18:	90                   	nop
  e26b19:	83 45 90 01          	add    DWORD PTR [rbp-0x70],0x1
  e26b1d:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  e26b20:	3b 85 7c ff ff ff    	cmp    eax,DWORD PTR [rbp-0x84]
  e26b26:	0f 9c c0             	setl   al
  e26b29:	84 c0                	test   al,al
  e26b2b:	0f 85 ac f5 ff ff    	jne    e260dd
  e26b31:	eb 01                	jmp    e26b34
  e26b33:	90                   	nop
  e26b34:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26b3b:	8b 80 f0 00 00 00    	mov    eax,DWORD PTR [rax+0xf0]
  e26b41:	85 c0                	test   eax,eax
  e26b43:	0f 8e 63 01 00 00    	jle    e26cac
  e26b49:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  e26b50:	48 89 c7             	mov    rdi,rax
  e26b53:	e8 3c 90 7d ff       	call   5ffb94
  e26b58:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  e26b5c:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  e26b61:	0f 84 28 01 00 00    	je     e26c8f
  e26b67:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e26b6b:	48 05 a8 03 00 00    	add    rax,0x3a8
  e26b71:	be 02 00 00 00       	mov    esi,0x2
  e26b76:	48 89 c7             	mov    rdi,rax
  e26b79:	e8 fe 2d 94 ff       	call   76997c
  e26b7e:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  e26b81:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  e26b85:	0f 8e 04 01 00 00    	jle    e26c8f
  e26b8b:	48 8b 05 36 79 06 01 	mov    rax,QWORD PTR [rip+0x1067936]        # 1e8e4c8
  e26b92:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  e26b99:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e26b9c:	89 d6                	mov    esi,edx
  e26b9e:	48 89 c7             	mov    rdi,rax
  e26ba1:	e8 da d2 6c ff       	call   4f3e80
  e26ba6:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  e26baa:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  e26baf:	74 1c                	je     e26bcd
  e26bb1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e26bb5:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  e26bbc:	98                   	cwde
  e26bbd:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  e26bc0:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  e26bc4:	7e 07                	jle    e26bcd
  e26bc6:	b8 01 00 00 00       	mov    eax,0x1
  e26bcb:	eb 05                	jmp    e26bd2
  e26bcd:	b8 00 00 00 00       	mov    eax,0x0
  e26bd2:	84 c0                	test   al,al
  e26bd4:	0f 84 b5 00 00 00    	je     e26c8f
  e26bda:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e26bde:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  e26be5:	0f bf d0             	movsx  edx,ax
  e26be8:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26bef:	8b 80 f0 00 00 00    	mov    eax,DWORD PTR [rax+0xf0]
  e26bf5:	89 d1                	mov    ecx,edx
  e26bf7:	0f af c8             	imul   ecx,eax
  e26bfa:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  e26bff:	89 c8                	mov    eax,ecx
  e26c01:	f7 ea                	imul   edx
  e26c03:	c1 fa 05             	sar    edx,0x5
  e26c06:	89 c8                	mov    eax,ecx
  e26c08:	c1 f8 1f             	sar    eax,0x1f
  e26c0b:	89 d1                	mov    ecx,edx
  e26c0d:	29 c1                	sub    ecx,eax
  e26c0f:	89 c8                	mov    eax,ecx
  e26c11:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  e26c14:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  e26c18:	7f 07                	jg     e26c21
  e26c1a:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  e26c21:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  e26c28:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  e26c2c:	8b 5d cc             	mov    ebx,DWORD PTR [rbp-0x34]
  e26c2f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e26c33:	49 89 c8             	mov    r8,rcx
  e26c36:	48 89 d1             	mov    rcx,rdx
  e26c39:	ba 02 00 00 00       	mov    edx,0x2
  e26c3e:	89 de                	mov    esi,ebx
  e26c40:	48 89 c7             	mov    rdi,rax
  e26c43:	e8 5c 67 92 ff       	call   74d3a4
  e26c48:	3b 45 c8             	cmp    eax,DWORD PTR [rbp-0x38]
  e26c4b:	0f 95 c0             	setne  al
  e26c4e:	84 c0                	test   al,al
  e26c50:	74 3d                	je     e26c8f
  e26c52:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e26c56:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  e26c5d:	0f bf d8             	movsx  ebx,ax
  e26c60:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e26c64:	48 89 c7             	mov    rdi,rax
  e26c67:	e8 5e 32 69 ff       	call   4b9eca
  e26c6c:	89 c2                	mov    edx,eax
  e26c6e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e26c72:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  e26c78:	89 d9                	mov    ecx,ebx
  e26c7a:	89 c6                	mov    esi,eax
  e26c7c:	48 8b 05 65 5d 06 01 	mov    rax,QWORD PTR [rip+0x1065d65]        # 1e8c9e8
  e26c83:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  e26c8a:	e8 a3 74 82 ff       	call   64e132
  e26c8f:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e26c96:	c7 80 f0 00 00 00 00 	mov    DWORD PTR [rax+0xf0],0x0
  e26c9d:	00 00 00 
  e26ca0:	eb 0a                	jmp    e26cac
  e26ca2:	90                   	nop
  e26ca3:	eb 07                	jmp    e26cac
  e26ca5:	90                   	nop
  e26ca6:	eb 04                	jmp    e26cac
  e26ca8:	90                   	nop
  e26ca9:	eb 01                	jmp    e26cac
  e26cab:	90                   	nop
  e26cac:	48 81 c4 c8 00 00 00 	add    rsp,0xc8
  e26cb3:	5b                   	pop    rbx
  e26cb4:	41 5c                	pop    r12
  e26cb6:	41 5d                	pop    r13
  e26cb8:	41 5e                	pop    r14
  e26cba:	41 5f                	pop    r15
  e26cbc:	c9                   	leave
  e26cbd:	c3                   	ret
