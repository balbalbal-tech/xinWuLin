; block materialization complete function

analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004bc7c8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x135c>:
  4bc7c8:	55                   	push   rbp
  4bc7c9:	48 89 e5             	mov    rbp,rsp
  4bc7cc:	41 57                	push   r15
  4bc7ce:	41 56                	push   r14
  4bc7d0:	41 55                	push   r13
  4bc7d2:	41 54                	push   r12
  4bc7d4:	53                   	push   rbx
  4bc7d5:	48 83 ec 48          	sub    rsp,0x48
  4bc7d9:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  4bc7dd:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  4bc7e0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc7e4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bc7e7:	0f af 45 a4          	imul   eax,DWORD PTR [rbp-0x5c]
  4bc7eb:	83 c0 01             	add    eax,0x1
  4bc7ee:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  4bc7f1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc7f5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc7f8:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4bc7fb:	48 63 d2             	movsxd rdx,edx
  4bc7fe:	48 c1 e2 03          	shl    rdx,0x3
  4bc802:	48 01 d0             	add    rax,rdx
  4bc805:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc808:	48 85 c0             	test   rax,rax
  4bc80b:	0f 85 2f 01 00 00    	jne    4bc940 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14d4>
  4bc811:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc815:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bc818:	83 e8 01             	sub    eax,0x1
  4bc81b:	48 63 d8             	movsxd rbx,eax
  4bc81e:	48 69 c3 46 03 00 00 	imul   rax,rbx,0x346
  4bc825:	48 83 c0 01          	add    rax,0x1
  4bc829:	48 c1 e0 03          	shl    rax,0x3
  4bc82d:	48 89 c7             	mov    rdi,rax
  4bc830:	e8 cb 87 e9 00       	call   1355000 <_Znam@@Base>
  4bc835:	49 89 c4             	mov    r12,rax
  4bc838:	4c 89 e0             	mov    rax,r12
  4bc83b:	48 89 18             	mov    QWORD PTR [rax],rbx
  4bc83e:	4c 89 e0             	mov    rax,r12
  4bc841:	4c 8d 68 08          	lea    r13,[rax+0x8]
  4bc845:	4d 89 ef             	mov    r15,r13
  4bc848:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  4bc84c:	49 89 c6             	mov    r14,rax
  4bc84f:	eb 13                	jmp    4bc864 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x13f8>
  4bc851:	4c 89 ff             	mov    rdi,r15
  4bc854:	e8 43 c7 0e 00       	call   5a8f9c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x776ce>
  4bc859:	49 81 c7 30 1a 00 00 	add    r15,0x1a30
  4bc860:	49 83 ee 01          	sub    r14,0x1
  4bc864:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  4bc868:	0f 95 c0             	setne  al
  4bc86b:	84 c0                	test   al,al
  4bc86d:	75 e2                	jne    4bc851 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x13e5>
  4bc86f:	eb 57                	jmp    4bc8c8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x145c>
  4bc871:	41 89 d7             	mov    r15d,edx
  4bc874:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  4bc878:	4d 85 ed             	test   r13,r13
  4bc87b:	74 29                	je     4bc8a6 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x143a>
  4bc87d:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  4bc881:	4c 29 f0             	sub    rax,r14
  4bc884:	48 69 c0 30 1a 00 00 	imul   rax,rax,0x1a30
  4bc88b:	49 8d 5c 05 00       	lea    rbx,[r13+rax*1+0x0]
  4bc890:	4c 39 eb             	cmp    rbx,r13
  4bc893:	74 11                	je     4bc8a6 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x143a>
  4bc895:	48 81 eb 30 1a 00 00 	sub    rbx,0x1a30
  4bc89c:	48 89 df             	mov    rdi,rbx
  4bc89f:	e8 58 c9 0e 00       	call   5a91fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7792e>
  4bc8a4:	eb ea                	jmp    4bc890 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1424>
  4bc8a6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4bc8aa:	49 63 d7             	movsxd rdx,r15d
  4bc8ad:	89 d3                	mov    ebx,edx
  4bc8af:	49 89 c5             	mov    r13,rax
  4bc8b2:	4c 89 e7             	mov    rdi,r12
  4bc8b5:	e8 06 7b e9 00       	call   13543c0 <_ZdaPv@@Base>
  4bc8ba:	4c 89 e8             	mov    rax,r13
  4bc8bd:	48 63 d3             	movsxd rdx,ebx
  4bc8c0:	48 89 c7             	mov    rdi,rax
  4bc8c3:	e8 60 ef f8 ff       	call   44b828 <_Unwind_Resume@plt>
  4bc8c8:	4c 89 e0             	mov    rax,r12
  4bc8cb:	48 83 c0 08          	add    rax,0x8
  4bc8cf:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  4bc8d3:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  4bc8d8:	74 66                	je     4bc940 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14d4>
  4bc8da:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc8de:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc8e1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4bc8e4:	48 63 d2             	movsxd rdx,edx
  4bc8e7:	48 c1 e2 03          	shl    rdx,0x3
  4bc8eb:	48 01 d0             	add    rax,rdx
  4bc8ee:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4bc8f2:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  4bc8f9:	eb 1c                	jmp    4bc917 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14ab>
  4bc8fb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4bc8ff:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  4bc903:	48 89 10             	mov    QWORD PTR [rax],rdx
  4bc906:	48 83 45 c0 08       	add    QWORD PTR [rbp-0x40],0x8
  4bc90b:	48 81 45 b8 30 1a 00 	add    QWORD PTR [rbp-0x48],0x1a30
  4bc912:	00 
  4bc913:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  4bc917:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc91b:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bc91e:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  4bc921:	0f 9f c0             	setg   al
  4bc924:	84 c0                	test   al,al
  4bc926:	75 d3                	jne    4bc8fb <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x148f>
  4bc928:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc92c:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4bc92f:	8d 50 01             	lea    edx,[rax+0x1]
  4bc932:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc936:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  4bc939:	b8 01 00 00 00       	mov    eax,0x1
  4bc93e:	eb 05                	jmp    4bc945 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14d9>
  4bc940:	b8 00 00 00 00       	mov    eax,0x0
  4bc945:	48 83 c4 48          	add    rsp,0x48
  4bc949:	5b                   	pop    rbx
  4bc94a:	41 5c                	pop    r12
  4bc94c:	41 5d                	pop    r13
  4bc94e:	41 5e                	pop    r14
  4bc950:	41 5f                	pop    r15
  4bc952:	c9                   	leave
  4bc953:	c3                   	ret

; reserve dense segmented NPC index

analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d5f80 <_ZN9KBlueBossD1Ev@@Base+0x149a>:
  4d5f80:	55                   	push   rbp
  4d5f81:	48 89 e5             	mov    rbp,rsp
  4d5f84:	53                   	push   rbx
  4d5f85:	48 83 ec 28          	sub    rsp,0x28
  4d5f89:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4d5f8d:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4d5f94:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
  4d5f9b:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4d5fa2:	e9 ad 00 00 00       	jmp    4d6054 <_ZN9KBlueBossD1Ev@@Base+0x156e>
  4d5fa7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d5fab:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d5faf:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4d5fb2:	48 63 d2             	movsxd rdx,edx
  4d5fb5:	48 c1 e2 04          	shl    rdx,0x4
  4d5fb9:	48 01 d0             	add    rax,rdx
  4d5fbc:	48 89 c7             	mov    rdi,rax
  4d5fbf:	e8 70 c7 fc ff       	call   4a2734 <_ZN6KMutexD1Ev@@Base+0x47028>
  4d5fc4:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4d5fc7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d5fcb:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d5fce:	83 e8 01             	sub    eax,0x1
  4d5fd1:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  4d5fd4:	74 6f                	je     4d6045 <_ZN9KBlueBossD1Ev@@Base+0x155f>
  4d5fd6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d5fda:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d5fdd:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  4d5fe0:	48 63 d2             	movsxd rdx,edx
  4d5fe3:	48 83 c2 01          	add    rdx,0x1
  4d5fe7:	48 c1 e2 03          	shl    rdx,0x3
  4d5feb:	48 01 d0             	add    rax,rdx
  4d5fee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d5ff1:	48 85 c0             	test   rax,rax
  4d5ff4:	74 41                	je     4d6037 <_ZN9KBlueBossD1Ev@@Base+0x1551>
  4d5ff6:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  4d5ffa:	75 11                	jne    4d600d <_ZN9KBlueBossD1Ev@@Base+0x1527>
  4d5ffc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6000:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4d6003:	8d 50 ff             	lea    edx,[rax-0x1]
  4d6006:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d600a:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  4d600d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6011:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d6015:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4d6018:	48 63 d2             	movsxd rdx,edx
  4d601b:	48 c1 e2 04          	shl    rdx,0x4
  4d601f:	48 01 d0             	add    rax,rdx
  4d6022:	be 01 00 00 00       	mov    esi,0x1
  4d6027:	48 89 c7             	mov    rdi,rax
  4d602a:	e8 57 b3 a8 00       	call   f61386 <_ZN8KMemListD1Ev@@Base+0x744>
  4d602f:	03 45 e0             	add    eax,DWORD PTR [rbp-0x20]
  4d6032:	e9 8b 00 00 00       	jmp    4d60c2 <_ZN9KBlueBossD1Ev@@Base+0x15dc>
  4d6037:	83 7d e4 ff          	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  4d603b:	75 09                	jne    4d6046 <_ZN9KBlueBossD1Ev@@Base+0x1560>
  4d603d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4d6040:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4d6043:	eb 01                	jmp    4d6046 <_ZN9KBlueBossD1Ev@@Base+0x1560>
  4d6045:	90                   	nop
  4d6046:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4d604a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d604e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d6051:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  4d6054:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6058:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4d605b:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  4d605e:	0f 9f c0             	setg   al
  4d6061:	84 c0                	test   al,al
  4d6063:	0f 85 3e ff ff ff    	jne    4d5fa7 <_ZN9KBlueBossD1Ev@@Base+0x14c1>
  4d6069:	83 7d e4 ff          	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  4d606d:	74 4e                	je     4d60bd <_ZN9KBlueBossD1Ev@@Base+0x15d7>
  4d606f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4d6072:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6076:	89 d6                	mov    esi,edx
  4d6078:	48 89 c7             	mov    rdi,rax
  4d607b:	e8 48 67 fe ff       	call   4bc7c8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x135c>
  4d6080:	85 c0                	test   eax,eax
  4d6082:	0f 95 c0             	setne  al
  4d6085:	84 c0                	test   al,al
  4d6087:	74 34                	je     4d60bd <_ZN9KBlueBossD1Ev@@Base+0x15d7>
  4d6089:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d608d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d6090:	89 c3                	mov    ebx,eax
  4d6092:	0f af 5d e4          	imul   ebx,DWORD PTR [rbp-0x1c]
  4d6096:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d609a:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d609e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4d60a1:	48 63 d2             	movsxd rdx,edx
  4d60a4:	48 c1 e2 04          	shl    rdx,0x4
  4d60a8:	48 01 d0             	add    rax,rdx
  4d60ab:	be 01 00 00 00       	mov    esi,0x1
  4d60b0:	48 89 c7             	mov    rdi,rax
  4d60b3:	e8 ce b2 a8 00       	call   f61386 <_ZN8KMemListD1Ev@@Base+0x744>
  4d60b8:	8d 04 03             	lea    eax,[rbx+rax*1]
  4d60bb:	eb 05                	jmp    4d60c2 <_ZN9KBlueBossD1Ev@@Base+0x15dc>
  4d60bd:	b8 00 00 00 00       	mov    eax,0x0
  4d60c2:	48 83 c4 28          	add    rsp,0x28
  4d60c6:	5b                   	pop    rbx
  4d60c7:	c9                   	leave
  4d60c8:	c3                   	ret

; return same pointer from table after reserve

analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d5220 <_ZN9KBlueBossD1Ev@@Base+0x73a>:
  4d5220:	55                   	push   rbp
  4d5221:	48 89 e5             	mov    rbp,rsp
  4d5224:	48 83 ec 20          	sub    rsp,0x20
  4d5228:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4d522c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4d5230:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5234:	48 89 c7             	mov    rdi,rax
  4d5237:	e8 44 0d 00 00       	call   4d5f80 <_ZN9KBlueBossD1Ev@@Base+0x149a>
  4d523c:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4d523f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4d5244:	74 31                	je     4d5277 <_ZN9KBlueBossD1Ev@@Base+0x791>
  4d5246:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4d524a:	74 20                	je     4d526c <_ZN9KBlueBossD1Ev@@Base+0x786>
  4d524c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5250:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d5253:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  4d5256:	48 63 d2             	movsxd rdx,edx
  4d5259:	48 c1 e2 03          	shl    rdx,0x3
  4d525d:	48 01 d0             	add    rax,rdx
  4d5260:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4d5263:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4d5267:	48 89 10             	mov    QWORD PTR [rax],rdx
  4d526a:	eb 0b                	jmp    4d5277 <_ZN9KBlueBossD1Ev@@Base+0x791>
  4d526c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4d5270:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4d5277:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4d527a:	c9                   	leave
  4d527b:	c3                   	ret

; separate actual NPC index setup

analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae3ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb20>:
  5ae3ee:	55                   	push   rbp
  5ae3ef:	48 89 e5             	mov    rbp,rsp
  5ae3f2:	48 83 ec 10          	sub    rsp,0x10
  5ae3f6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ae3fa:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5ae3fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae401:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5ae404:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  5ae407:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae40b:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5ae40e:	89 90 08 01 00 00    	mov    DWORD PTR [rax+0x108],edx
  5ae414:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae418:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  5ae41c:	48 81 c2 18 01 00 00 	add    rdx,0x118
  5ae423:	48 89 c6             	mov    rsi,rax
  5ae426:	48 89 d7             	mov    rdi,rdx
  5ae429:	e8 1a ba 03 00       	call   5e9e48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb857a>
  5ae42e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae432:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5ae435:	89 90 d8 14 00 00    	mov    DWORD PTR [rax+0x14d8],edx
  5ae43b:	c9                   	leave
  5ae43c:	c3                   	ret

