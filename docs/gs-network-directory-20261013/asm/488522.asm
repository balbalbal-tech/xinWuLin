
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000488522:
  488522:	55                   	push   rbp
  488523:	48 89 e5             	mov    rbp,rsp
  488526:	53                   	push   rbx
  488527:	48 83 ec 68          	sub    rsp,0x68
  48852b:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  48852f:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  488532:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  488536:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
  48853a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  48853e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  488542:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  488546:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  488549:	3c 5d                	cmp    al,0x5d
  48854b:	75 20                	jne    48856d
  48854d:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  488550:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  488554:	ba 00 00 00 00       	mov    edx,0x0
  488559:	89 ce                	mov    esi,ecx
  48855b:	48 89 c7             	mov    rdi,rax
  48855e:	e8 33 02 00 00       	call   488796
  488563:	b8 00 00 00 00       	mov    eax,0x0
  488568:	e9 eb 00 00 00       	jmp    488658
  48856d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  488571:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  488574:	3c 5e                	cmp    al,0x5e
  488576:	0f 85 d7 00 00 00    	jne    488653
  48857c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  488580:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  488584:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  488587:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  48858b:	89 d6                	mov    esi,edx
  48858d:	48 89 c7             	mov    rdi,rax
  488590:	e8 f3 31 fd ff       	call   45b788
  488595:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  488598:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  48859b:	48 63 c8             	movsxd rcx,eax
  48859e:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  4885a2:	48 8b 05 d7 33 ad 01 	mov    rax,QWORD PTR [rip+0x1ad33d7]        # 1f5b980
  4885a9:	be 02 00 00 00       	mov    esi,0x2
  4885ae:	48 89 c7             	mov    rdi,rax
  4885b1:	e8 a0 cf 1e 00       	call   675556
  4885b6:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4885bd:	48 8b 05 4c d3 ad 01 	mov    rax,QWORD PTR [rip+0x1add34c]        # 1f65910
  4885c4:	48 85 c0             	test   rax,rax
  4885c7:	74 3e                	je     488607
  4885c9:	48 8b 05 40 d3 ad 01 	mov    rax,QWORD PTR [rip+0x1add340]        # 1f65910
  4885d0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4885d3:	48 83 c0 20          	add    rax,0x20
  4885d7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4885da:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4885de:	48 8d 7a 01          	lea    rdi,[rdx+0x1]
  4885e2:	48 8b 1d 27 d3 ad 01 	mov    rbx,QWORD PTR [rip+0x1add327]        # 1f65910
  4885e9:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  4885ed:	48 8d 75 b0          	lea    rsi,[rbp-0x50]
  4885f1:	48 89 d1             	mov    rcx,rdx
  4885f4:	48 89 fa             	mov    rdx,rdi
  4885f7:	48 89 df             	mov    rdi,rbx
  4885fa:	ff d0                	call   rax
  4885fc:	84 c0                	test   al,al
  4885fe:	74 07                	je     488607
  488600:	b8 01 00 00 00       	mov    eax,0x1
  488605:	eb 05                	jmp    48860c
  488607:	b8 00 00 00 00       	mov    eax,0x0
  48860c:	84 c0                	test   al,al
  48860e:	74 07                	je     488617
  488610:	b8 01 00 00 00       	mov    eax,0x1
  488615:	eb 41                	jmp    488658
  488617:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  48861a:	85 c0                	test   eax,eax
  48861c:	75 18                	jne    488636
  48861e:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  488621:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  488625:	ba 01 00 00 00       	mov    edx,0x1
  48862a:	89 ce                	mov    esi,ecx
  48862c:	48 89 c7             	mov    rdi,rax
  48862f:	e8 b4 37 01 00       	call   49bde8
  488634:	eb 16                	jmp    48864c
  488636:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  488639:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  48863d:	ba 01 00 00 00       	mov    edx,0x1
  488642:	89 ce                	mov    esi,ecx
  488644:	48 89 c7             	mov    rdi,rax
  488647:	e8 14 00 00 00       	call   488660
  48864c:	b8 00 00 00 00       	mov    eax,0x0
  488651:	eb 05                	jmp    488658
  488653:	b8 00 00 00 00       	mov    eax,0x0
  488658:	48 83 c4 68          	add    rsp,0x68
  48865c:	5b                   	pop    rbx
  48865d:	c9                   	leave
  48865e:	c3                   	ret
