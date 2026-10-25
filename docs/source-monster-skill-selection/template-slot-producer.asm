
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f76a8:
  5f76a8:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5f76af:	e9 0c 01 00 00       	jmp    5f77c0
  5f76b4:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f76bb:	48 89 c7             	mov    rdi,rax
  5f76be:	e8 83 34 ec ff       	call   4bab46
  5f76c3:	48 89 c3             	mov    rbx,rax
  5f76c6:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f76c9:	48 83 c0 50          	add    rax,0x50
  5f76cd:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f76d0:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f76d3:	89 d0                	mov    eax,edx
  5f76d5:	01 c0                	add    eax,eax
  5f76d7:	01 d0                	add    eax,edx
  5f76d9:	8d 50 1a             	lea    edx,[rax+0x1a]
  5f76dc:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f76e3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f76e6:	49 89 c8             	mov    r8,rcx
  5f76e9:	b9 00 00 00 00       	mov    ecx,0x0
  5f76ee:	89 c6                	mov    esi,eax
  5f76f0:	48 89 df             	mov    rdi,rbx
  5f76f3:	41 ff d1             	call   r9
  5f76f6:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f76f9:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f76ff:	48 63 d2             	movsxd rdx,edx
  5f7702:	48 83 c2 40          	add    rdx,0x40
  5f7706:	66 89 84 55 40 fa ff 	mov    WORD PTR [rbp+rdx*2-0x5c0],ax
  5f770d:	ff 
  5f770e:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7715:	48 89 c7             	mov    rdi,rax
  5f7718:	e8 29 34 ec ff       	call   4bab46
  5f771d:	48 89 c3             	mov    rbx,rax
  5f7720:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f7723:	48 83 c0 50          	add    rax,0x50
  5f7727:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f772a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f772d:	89 d0                	mov    eax,edx
  5f772f:	01 c0                	add    eax,eax
  5f7731:	01 d0                	add    eax,edx
  5f7733:	8d 50 1b             	lea    edx,[rax+0x1b]
  5f7736:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f773d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f7740:	49 89 c8             	mov    r8,rcx
  5f7743:	b9 00 00 00 00       	mov    ecx,0x0
  5f7748:	89 c6                	mov    esi,eax
  5f774a:	48 89 df             	mov    rdi,rbx
  5f774d:	41 ff d1             	call   r9
  5f7750:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f7753:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7759:	48 63 d2             	movsxd rdx,edx
  5f775c:	48 83 c2 40          	add    rdx,0x40
  5f7760:	66 89 84 55 48 fa ff 	mov    WORD PTR [rbp+rdx*2-0x5b8],ax
  5f7767:	ff 
  5f7768:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f776f:	48 89 c7             	mov    rdi,rax
  5f7772:	e8 cf 33 ec ff       	call   4bab46
  5f7777:	48 89 c3             	mov    rbx,rax
  5f777a:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f777d:	48 83 c0 50          	add    rax,0x50
  5f7781:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f7784:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f7787:	89 d0                	mov    eax,edx
  5f7789:	01 c0                	add    eax,eax
  5f778b:	01 d0                	add    eax,edx
  5f778d:	8d 50 1c             	lea    edx,[rax+0x1c]
  5f7790:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f7797:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f779a:	49 89 c8             	mov    r8,rcx
  5f779d:	b9 00 00 00 00       	mov    ecx,0x0
  5f77a2:	89 c6                	mov    esi,eax
  5f77a4:	48 89 df             	mov    rdi,rbx
  5f77a7:	41 ff d1             	call   r9
  5f77aa:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5f77ad:	8b 95 d8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x328]
  5f77b3:	48 98                	cdqe
  5f77b5:	88 94 05 d0 fa ff ff 	mov    BYTE PTR [rbp+rax*1-0x530],dl
  5f77bc:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  5f77c0:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  5f77c4:	0f 9e c0             	setle  al
  5f77c7:	84 c0                	test   al,al
  5f77c9:	0f 85 e5 fe ff ff    	jne    5f76b4
