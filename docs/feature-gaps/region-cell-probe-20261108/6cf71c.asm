Static verified ELF disassembly; nearest-symbol annotations removed.

  6cf71c:	55                   	push   rbp
  6cf71d:	48 89 e5             	mov    rbp,rsp
  6cf720:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6cf724:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6cf727:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  6cf72a:	89 4d dc             	mov    DWORD PTR [rbp-0x24],ecx
  6cf72d:	44 89 45 d8          	mov    DWORD PTR [rbp-0x28],r8d
  6cf731:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6cf738:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6cf73b:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6cf73e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf742:	48 63 d2             	movsxd rdx,edx
  6cf745:	48 63 c9             	movsxd rcx,ecx
  6cf748:	48 c1 e1 05          	shl    rcx,0x5
  6cf74c:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6cf750:	48 83 c2 5c          	add    rdx,0x5c
  6cf754:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  6cf757:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6cf75a:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6cf75d:	83 e0 0f             	and    eax,0xf
  6cf760:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  6cf763:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6cf766:	c1 f8 04             	sar    eax,0x4
  6cf769:	83 e0 0f             	and    eax,0xf
  6cf76c:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  6cf76f:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cf772:	83 f8 03             	cmp    eax,0x3
  6cf775:	74 2f                	je     6cf7a6
  6cf777:	83 f8 03             	cmp    eax,0x3
  6cf77a:	7f 07                	jg     6cf783
  6cf77c:	83 f8 02             	cmp    eax,0x2
  6cf77f:	74 0e                	je     6cf78f
  6cf781:	eb 63                	jmp    6cf7e6
  6cf783:	83 f8 04             	cmp    eax,0x4
  6cf786:	74 2f                	je     6cf7b7
  6cf788:	83 f8 05             	cmp    eax,0x5
  6cf78b:	74 3b                	je     6cf7c8
  6cf78d:	eb 57                	jmp    6cf7e6
  6cf78f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cf792:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cf795:	8d 04 02             	lea    eax,[rdx+rax*1]
  6cf798:	83 f8 20             	cmp    eax,0x20
  6cf79b:	7e 42                	jle    6cf7df
  6cf79d:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6cf7a4:	eb 40                	jmp    6cf7e6
  6cf7a6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cf7a9:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  6cf7ac:	7d 34                	jge    6cf7e2
  6cf7ae:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6cf7b5:	eb 2f                	jmp    6cf7e6
  6cf7b7:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cf7ba:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  6cf7bd:	7e 26                	jle    6cf7e5
  6cf7bf:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6cf7c6:	eb 1e                	jmp    6cf7e6
  6cf7c8:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cf7cb:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cf7ce:	8d 04 02             	lea    eax,[rdx+rax*1]
  6cf7d1:	83 f8 1f             	cmp    eax,0x1f
  6cf7d4:	7f 10                	jg     6cf7e6
  6cf7d6:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6cf7dd:	eb 07                	jmp    6cf7e6
  6cf7df:	90                   	nop
  6cf7e0:	eb 04                	jmp    6cf7e6
  6cf7e2:	90                   	nop
  6cf7e3:	eb 01                	jmp    6cf7e6
  6cf7e5:	90                   	nop
  6cf7e6:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  6cf7ea:	74 05                	je     6cf7f1
  6cf7ec:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6cf7ef:	eb 61                	jmp    6cf852
  6cf7f1:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  6cf7f4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6cf7f7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6cf7fb:	48 98                	cdqe
  6cf7fd:	48 63 c9             	movsxd rcx,ecx
  6cf800:	48 c1 e1 04          	shl    rcx,0x4
  6cf804:	48 01 ca             	add    rdx,rcx
  6cf807:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cf80b:	48 05 70 15 00 00    	add    rax,0x1570
  6cf811:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cf814:	84 c0                	test   al,al
  6cf816:	74 07                	je     6cf81f
  6cf818:	b8 05 00 00 00       	mov    eax,0x5
  6cf81d:	eb 33                	jmp    6cf852
  6cf81f:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  6cf822:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6cf825:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6cf829:	48 98                	cdqe
  6cf82b:	48 63 c9             	movsxd rcx,ecx
  6cf82e:	48 c1 e1 04          	shl    rcx,0x4
  6cf832:	48 01 ca             	add    rdx,rcx
  6cf835:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cf839:	48 05 70 11 00 00    	add    rax,0x1170
  6cf83f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cf842:	84 c0                	test   al,al
  6cf844:	74 07                	je     6cf84d
  6cf846:	b8 04 00 00 00       	mov    eax,0x4
  6cf84b:	eb 05                	jmp    6cf852
  6cf84d:	b8 00 00 00 00       	mov    eax,0x0
  6cf852:	c9                   	leave
  6cf853:	c3                   	ret
