
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000069e64c:
  69e64c:	55                   	push   rbp
  69e64d:	48 89 e5             	mov    rbp,rsp
  69e650:	48 83 ec 50          	sub    rsp,0x50
  69e654:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  69e658:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  69e65b:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  69e65e:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  69e661:	48 8b 05 60 fe 7e 01 	mov    rax,QWORD PTR [rip+0x17efe60]        # 1e8e4c8
  69e668:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  69e66f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  69e672:	89 d6                	mov    esi,edx
  69e674:	48 89 c7             	mov    rdi,rax
  69e677:	e8 b2 cd e1 ff       	call   4bb42e
  69e67c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  69e680:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  69e685:	75 0a                	jne    69e691
  69e687:	b8 00 00 00 00       	mov    eax,0x0
  69e68c:	e9 88 03 00 00       	jmp    69ea19
  69e691:	48 8b 05 30 fe 7e 01 	mov    rax,QWORD PTR [rip+0x17efe30]        # 1e8e4c8
  69e698:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  69e69f:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  69e6a2:	89 d6                	mov    esi,edx
  69e6a4:	48 89 c7             	mov    rdi,rax
  69e6a7:	e8 82 cd e1 ff       	call   4bb42e
  69e6ac:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  69e6b0:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  69e6b5:	75 0a                	jne    69e6c1
  69e6b7:	b8 00 00 00 00       	mov    eax,0x0
  69e6bc:	e9 58 03 00 00       	jmp    69ea19
  69e6c1:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  69e6c5:	7e 22                	jle    69e6e9
  69e6c7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  69e6cb:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69e6ce:	ba 01 00 00 00       	mov    edx,0x1
  69e6d3:	89 c6                	mov    esi,eax
  69e6d5:	48 8b 05 44 f2 7e 01 	mov    rax,QWORD PTR [rip+0x17ef244]        # 1e8d920
  69e6dc:	48 89 c7             	mov    rdi,rax
  69e6df:	e8 d4 8a f3 ff       	call   5d71b8
  69e6e4:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  69e6e7:	7d 07                	jge    69e6f0
  69e6e9:	b8 01 00 00 00       	mov    eax,0x1
  69e6ee:	eb 05                	jmp    69e6f5
  69e6f0:	b8 00 00 00 00       	mov    eax,0x0
  69e6f5:	84 c0                	test   al,al
  69e6f7:	74 0a                	je     69e703
  69e6f9:	b8 00 00 00 00       	mov    eax,0x0
  69e6fe:	e9 16 03 00 00       	jmp    69ea19
  69e703:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  69e706:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  69e70a:	48 63 d0             	movsxd rdx,eax
  69e70d:	48 89 d0             	mov    rax,rdx
  69e710:	48 c1 e0 02          	shl    rax,0x2
  69e714:	48 01 d0             	add    rax,rdx
  69e717:	48 01 c0             	add    rax,rax
  69e71a:	48 01 d0             	add    rax,rdx
  69e71d:	48 c1 e0 05          	shl    rax,0x5
  69e721:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69e725:	48 05 94 00 00 00    	add    rax,0x94
  69e72b:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69e72e:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  69e731:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  69e734:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  69e737:	b9 01 00 00 00       	mov    ecx,0x1
  69e73c:	89 c6                	mov    esi,eax
  69e73e:	48 8b 05 83 fd 7e 01 	mov    rax,QWORD PTR [rip+0x17efd83]        # 1e8e4c8
  69e745:	48 8d 78 28          	lea    rdi,[rax+0x28]
  69e749:	e8 bc a7 e2 ff       	call   4c8f0a
  69e74e:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  69e751:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  69e754:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  69e757:	81 7d f4 00 02 00 00 	cmp    DWORD PTR [rbp-0xc],0x200
  69e75e:	74 09                	je     69e769
  69e760:	81 7d f4 00 04 00 00 	cmp    DWORD PTR [rbp-0xc],0x400
  69e767:	75 07                	jne    69e770
  69e769:	c7 45 f4 04 00 00 00 	mov    DWORD PTR [rbp-0xc],0x4
  69e770:	81 65 f4 3e 20 0e 00 	and    DWORD PTR [rbp-0xc],0xe203e
  69e777:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  69e77a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  69e77d:	21 d0                	and    eax,edx
  69e77f:	85 c0                	test   eax,eax
  69e781:	75 0a                	jne    69e78d
  69e783:	b8 00 00 00 00       	mov    eax,0x0
  69e788:	e9 8c 02 00 00       	jmp    69ea19
  69e78d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  69e790:	83 f8 20             	cmp    eax,0x20
  69e793:	0f 84 fa 00 00 00    	je     69e893
  69e799:	83 f8 20             	cmp    eax,0x20
  69e79c:	7f 13                	jg     69e7b1
  69e79e:	83 f8 08             	cmp    eax,0x8
  69e7a1:	74 34                	je     69e7d7
  69e7a3:	83 f8 10             	cmp    eax,0x10
  69e7a6:	0f 84 e7 00 00 00    	je     69e893
  69e7ac:	e9 63 02 00 00       	jmp    69ea14
  69e7b1:	3d 00 00 02 00       	cmp    eax,0x20000
  69e7b6:	0f 84 99 01 00 00    	je     69e955
  69e7bc:	3d 00 00 04 00       	cmp    eax,0x40000
  69e7c1:	0f 84 8e 01 00 00    	je     69e955
  69e7c7:	3d 00 20 00 00       	cmp    eax,0x2000
  69e7cc:	0f 84 83 01 00 00    	je     69e955
  69e7d2:	e9 3d 02 00 00       	jmp    69ea14
  69e7d7:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e7da:	83 e0 40             	and    eax,0x40
  69e7dd:	85 c0                	test   eax,eax
  69e7df:	75 1c                	jne    69e7fd
  69e7e1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e7e4:	25 80 00 00 00       	and    eax,0x80
  69e7e9:	85 c0                	test   eax,eax
  69e7eb:	75 10                	jne    69e7fd
  69e7ed:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e7f0:	25 00 01 00 00       	and    eax,0x100
  69e7f5:	85 c0                	test   eax,eax
  69e7f7:	0f 84 04 02 00 00    	je     69ea01
  69e7fd:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e800:	83 e0 40             	and    eax,0x40
  69e803:	85 c0                	test   eax,eax
  69e805:	74 0f                	je     69e816
  69e807:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e80b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  69e811:	83 f8 05             	cmp    eax,0x5
  69e814:	74 66                	je     69e87c
  69e816:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e819:	25 80 00 00 00       	and    eax,0x80
  69e81e:	85 c0                	test   eax,eax
  69e820:	74 2b                	je     69e84d
  69e822:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e826:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  69e82c:	83 f8 05             	cmp    eax,0x5
  69e82f:	74 1c                	je     69e84d
  69e831:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e835:	48 05 c0 01 00 00    	add    rax,0x1c0
  69e83b:	be 9b 00 00 00       	mov    esi,0x9b
  69e840:	48 89 c7             	mov    rdi,rax
  69e843:	e8 f2 5f e3 ff       	call   4d483a
  69e848:	83 f8 06             	cmp    eax,0x6
  69e84b:	75 2f                	jne    69e87c
  69e84d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e850:	25 00 01 00 00       	and    eax,0x100
  69e855:	85 c0                	test   eax,eax
  69e857:	74 1c                	je     69e875
  69e859:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e85d:	48 05 c0 01 00 00    	add    rax,0x1c0
  69e863:	be 9b 00 00 00       	mov    esi,0x9b
  69e868:	48 89 c7             	mov    rdi,rax
  69e86b:	e8 ca 5f e3 ff       	call   4d483a
  69e870:	83 f8 06             	cmp    eax,0x6
  69e873:	74 07                	je     69e87c
  69e875:	b8 01 00 00 00       	mov    eax,0x1
  69e87a:	eb 05                	jmp    69e881
  69e87c:	b8 00 00 00 00       	mov    eax,0x0
  69e881:	84 c0                	test   al,al
  69e883:	0f 84 7b 01 00 00    	je     69ea04
  69e889:	b8 00 00 00 00       	mov    eax,0x0
  69e88e:	e9 86 01 00 00       	jmp    69ea19
  69e893:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e896:	25 00 02 00 00       	and    eax,0x200
  69e89b:	85 c0                	test   eax,eax
  69e89d:	75 28                	jne    69e8c7
  69e89f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e8a2:	25 00 04 00 00       	and    eax,0x400
  69e8a7:	85 c0                	test   eax,eax
  69e8a9:	75 1c                	jne    69e8c7
  69e8ab:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e8ae:	25 00 08 00 00       	and    eax,0x800
  69e8b3:	85 c0                	test   eax,eax
  69e8b5:	75 10                	jne    69e8c7
  69e8b7:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e8ba:	25 00 10 00 00       	and    eax,0x1000
  69e8bf:	85 c0                	test   eax,eax
  69e8c1:	0f 84 40 01 00 00    	je     69ea07
  69e8c7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e8cb:	48 89 c7             	mov    rdi,rax
  69e8ce:	e8 fb 5f e3 ff       	call   4d48ce
  69e8d3:	89 c6                	mov    esi,eax
  69e8d5:	48 8b 05 44 f0 7e 01 	mov    rax,QWORD PTR [rip+0x17ef044]        # 1e8d920
  69e8dc:	48 89 c7             	mov    rdi,rax
  69e8df:	e8 8a 88 f3 ff       	call   5d716e
  69e8e4:	0f be c0             	movsx  eax,al
  69e8e7:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  69e8ea:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e8ed:	25 00 02 00 00       	and    eax,0x200
  69e8f2:	85 c0                	test   eax,eax
  69e8f4:	74 0a                	je     69e900
  69e8f6:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  69e8fa:	0f 84 0a 01 00 00    	je     69ea0a
  69e900:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e903:	25 00 04 00 00       	and    eax,0x400
  69e908:	85 c0                	test   eax,eax
  69e90a:	74 0a                	je     69e916
  69e90c:	83 7d f8 01          	cmp    DWORD PTR [rbp-0x8],0x1
  69e910:	0f 84 f7 00 00 00    	je     69ea0d
  69e916:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e919:	25 00 08 00 00       	and    eax,0x800
  69e91e:	85 c0                	test   eax,eax
  69e920:	74 0a                	je     69e92c
  69e922:	83 7d f8 02          	cmp    DWORD PTR [rbp-0x8],0x2
  69e926:	0f 84 e4 00 00 00    	je     69ea10
  69e92c:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e92f:	25 00 10 00 00       	and    eax,0x1000
  69e934:	85 c0                	test   eax,eax
  69e936:	74 13                	je     69e94b
  69e938:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e93c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  69e942:	83 f8 05             	cmp    eax,0x5
  69e945:	0f 84 c8 00 00 00    	je     69ea13
  69e94b:	b8 00 00 00 00       	mov    eax,0x0
  69e950:	e9 c4 00 00 00       	jmp    69ea19
  69e955:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e958:	25 00 40 00 00       	and    eax,0x4000
  69e95d:	85 c0                	test   eax,eax
  69e95f:	75 1c                	jne    69e97d
  69e961:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e964:	25 00 80 00 00       	and    eax,0x8000
  69e969:	85 c0                	test   eax,eax
  69e96b:	75 10                	jne    69e97d
  69e96d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e970:	25 00 00 01 00       	and    eax,0x10000
  69e975:	85 c0                	test   eax,eax
  69e977:	0f 84 97 00 00 00    	je     69ea14
  69e97d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e981:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  69e987:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  69e98a:	b9 01 00 00 00       	mov    ecx,0x1
  69e98f:	89 c6                	mov    esi,eax
  69e991:	48 8b 05 30 fb 7e 01 	mov    rax,QWORD PTR [rip+0x17efb30]        # 1e8e4c8
  69e998:	48 8d 78 28          	lea    rdi,[rax+0x28]
  69e99c:	e8 69 a5 e2 ff       	call   4c8f0a
  69e9a1:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  69e9a4:	81 7d fc 00 02 00 00 	cmp    DWORD PTR [rbp-0x4],0x200
  69e9ab:	74 09                	je     69e9b6
  69e9ad:	81 7d fc 00 04 00 00 	cmp    DWORD PTR [rbp-0x4],0x400
  69e9b4:	75 07                	jne    69e9bd
  69e9b6:	c7 45 fc 04 00 00 00 	mov    DWORD PTR [rbp-0x4],0x4
  69e9bd:	81 65 fc 3e 20 0e 00 	and    DWORD PTR [rbp-0x4],0xe203e
  69e9c4:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e9c7:	25 00 40 00 00       	and    eax,0x4000
  69e9cc:	85 c0                	test   eax,eax
  69e9ce:	74 06                	je     69e9d6
  69e9d0:	83 7d fc 02          	cmp    DWORD PTR [rbp-0x4],0x2
  69e9d4:	74 3e                	je     69ea14
  69e9d6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e9d9:	25 00 80 00 00       	and    eax,0x8000
  69e9de:	85 c0                	test   eax,eax
  69e9e0:	74 06                	je     69e9e8
  69e9e2:	83 7d fc 04          	cmp    DWORD PTR [rbp-0x4],0x4
  69e9e6:	74 2c                	je     69ea14
  69e9e8:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e9eb:	25 00 00 01 00       	and    eax,0x10000
  69e9f0:	85 c0                	test   eax,eax
  69e9f2:	74 06                	je     69e9fa
  69e9f4:	83 7d fc 08          	cmp    DWORD PTR [rbp-0x4],0x8
  69e9f8:	74 1a                	je     69ea14
  69e9fa:	b8 00 00 00 00       	mov    eax,0x0
  69e9ff:	eb 18                	jmp    69ea19
  69ea01:	90                   	nop
  69ea02:	eb 10                	jmp    69ea14
  69ea04:	90                   	nop
  69ea05:	eb 0d                	jmp    69ea14
  69ea07:	90                   	nop
  69ea08:	eb 0a                	jmp    69ea14
  69ea0a:	90                   	nop
  69ea0b:	eb 07                	jmp    69ea14
  69ea0d:	90                   	nop
  69ea0e:	eb 04                	jmp    69ea14
  69ea10:	90                   	nop
  69ea11:	eb 01                	jmp    69ea14
  69ea13:	90                   	nop
  69ea14:	b8 01 00 00 00       	mov    eax,0x1
  69ea19:	c9                   	leave
  69ea1a:	c3                   	ret
