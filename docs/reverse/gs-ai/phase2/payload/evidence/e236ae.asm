
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e236ae:
  e236ae:	55                   	push   rbp
  e236af:	48 89 e5             	mov    rbp,rsp
  e236b2:	53                   	push   rbx
  e236b3:	48 83 ec 58          	sub    rsp,0x58
  e236b7:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  e236bb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e236bf:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  e236c2:	85 c0                	test   eax,eax
  e236c4:	0f 8e 54 04 00 00    	jle    e23b1e
  e236ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e236ce:	8b 40 4c             	mov    eax,DWORD PTR [rax+0x4c]
  e236d1:	85 c0                	test   eax,eax
  e236d3:	7f 1b                	jg     e236f0
  e236d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e236d9:	ba 00 00 00 00       	mov    edx,0x0
  e236de:	be 01 00 00 00       	mov    esi,0x1
  e236e3:	48 89 c7             	mov    rdi,rax
  e236e6:	e8 d9 3e 00 00       	call   e275c4
  e236eb:	e9 2f 04 00 00       	jmp    e23b1f
  e236f0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e236f4:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e236f7:	48 8b 05 ca ad 06 01 	mov    rax,QWORD PTR [rip+0x106adca]        # 1e8e4c8
  e236fe:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e23705:	89 d6                	mov    esi,edx
  e23707:	48 89 c7             	mov    rdi,rax
  e2370a:	e8 1f 7d 69 ff       	call   4bb42e
  e2370f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  e23713:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  e23718:	74 29                	je     e23743
  e2371a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e2371e:	48 89 c7             	mov    rdi,rax
  e23721:	e8 a4 67 69 ff       	call   4b9eca
  e23726:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e2372a:	8b 52 50             	mov    edx,DWORD PTR [rdx+0x50]
  e2372d:	39 d0                	cmp    eax,edx
  e2372f:	75 12                	jne    e23743
  e23731:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e23735:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  e23738:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2373c:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e2373f:	39 c2                	cmp    edx,eax
  e23741:	74 07                	je     e2374a
  e23743:	b8 01 00 00 00       	mov    eax,0x1
  e23748:	eb 05                	jmp    e2374f
  e2374a:	b8 00 00 00 00       	mov    eax,0x0
  e2374f:	84 c0                	test   al,al
  e23751:	74 1b                	je     e2376e
  e23753:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23757:	ba 00 00 00 00       	mov    edx,0x0
  e2375c:	be 01 00 00 00       	mov    esi,0x1
  e23761:	48 89 c7             	mov    rdi,rax
  e23764:	e8 5b 3e 00 00       	call   e275c4
  e23769:	e9 b1 03 00 00       	jmp    e23b1f
  e2376e:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  e23775:	00 
  e23776:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2377a:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e2377d:	89 c6                	mov    esi,eax
  e2377f:	48 8b 05 7a 5e 06 01 	mov    rax,QWORD PTR [rip+0x1065e7a]        # 1e89600
  e23786:	48 89 c7             	mov    rdi,rax
  e23789:	e8 92 82 87 ff       	call   69ba20
  e2378e:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e23791:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e23794:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e23797:	83 f8 01             	cmp    eax,0x1
  e2379a:	74 0a                	je     e237a6
  e2379c:	83 f8 04             	cmp    eax,0x4
  e2379f:	74 5e                	je     e237ff
  e237a1:	e9 5c 01 00 00       	jmp    e23902
  e237a6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e237aa:	be 05 00 00 00       	mov    esi,0x5
  e237af:	48 89 c7             	mov    rdi,rax
  e237b2:	e8 4f 11 6b ff       	call   4d4906
  e237b7:	85 c0                	test   eax,eax
  e237b9:	75 15                	jne    e237d0
  e237bb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e237bf:	be 06 00 00 00       	mov    esi,0x6
  e237c4:	48 89 c7             	mov    rdi,rax
  e237c7:	e8 3a 11 6b ff       	call   4d4906
  e237cc:	85 c0                	test   eax,eax
  e237ce:	74 07                	je     e237d7
  e237d0:	b8 01 00 00 00       	mov    eax,0x1
  e237d5:	eb 05                	jmp    e237dc
  e237d7:	b8 00 00 00 00       	mov    eax,0x0
  e237dc:	84 c0                	test   al,al
  e237de:	0f 84 1d 01 00 00    	je     e23901
  e237e4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e237e8:	ba 00 00 00 00       	mov    edx,0x0
  e237ed:	be 01 00 00 00       	mov    esi,0x1
  e237f2:	48 89 c7             	mov    rdi,rax
  e237f5:	e8 ca 3d 00 00       	call   e275c4
  e237fa:	e9 20 03 00 00       	jmp    e23b1f
  e237ff:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e23803:	be 05 00 00 00       	mov    esi,0x5
  e23808:	48 89 c7             	mov    rdi,rax
  e2380b:	e8 f6 10 6b ff       	call   4d4906
  e23810:	85 c0                	test   eax,eax
  e23812:	75 15                	jne    e23829
  e23814:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e23818:	be 06 00 00 00       	mov    esi,0x6
  e2381d:	48 89 c7             	mov    rdi,rax
  e23820:	e8 e1 10 6b ff       	call   4d4906
  e23825:	85 c0                	test   eax,eax
  e23827:	74 3d                	je     e23866
  e23829:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2382d:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e23831:	48 85 c0             	test   rax,rax
  e23834:	74 30                	je     e23866
  e23836:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2383a:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e2383e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e23841:	48 83 c0 10          	add    rax,0x10
  e23845:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e23848:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e2384c:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e23850:	be 04 00 00 00       	mov    esi,0x4
  e23855:	48 89 d7             	mov    rdi,rdx
  e23858:	ff d0                	call   rax
  e2385a:	83 f8 1c             	cmp    eax,0x1c
  e2385d:	75 07                	jne    e23866
  e2385f:	b8 01 00 00 00       	mov    eax,0x1
  e23864:	eb 05                	jmp    e2386b
  e23866:	b8 00 00 00 00       	mov    eax,0x0
  e2386b:	84 c0                	test   al,al
  e2386d:	74 1b                	je     e2388a
  e2386f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23873:	ba 00 00 00 00       	mov    edx,0x0
  e23878:	be 01 00 00 00       	mov    esi,0x1
  e2387d:	48 89 c7             	mov    rdi,rax
  e23880:	e8 3f 3d 00 00       	call   e275c4
  e23885:	e9 95 02 00 00       	jmp    e23b1f
  e2388a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2388e:	8b 40 5c             	mov    eax,DWORD PTR [rax+0x5c]
  e23891:	85 c0                	test   eax,eax
  e23893:	7e 6d                	jle    e23902
  e23895:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23899:	8b 50 5c             	mov    edx,DWORD PTR [rax+0x5c]
  e2389c:	48 8b 05 25 ac 06 01 	mov    rax,QWORD PTR [rip+0x106ac25]        # 1e8e4c8
  e238a3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e238aa:	89 d6                	mov    esi,edx
  e238ac:	48 89 c7             	mov    rdi,rax
  e238af:	e8 7a 7b 69 ff       	call   4bb42e
  e238b4:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  e238b8:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  e238bd:	74 17                	je     e238d6
  e238bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e238c3:	48 89 c7             	mov    rdi,rax
  e238c6:	e8 ff 65 69 ff       	call   4b9eca
  e238cb:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e238cf:	8b 52 60             	mov    edx,DWORD PTR [rdx+0x60]
  e238d2:	39 d0                	cmp    eax,edx
  e238d4:	74 07                	je     e238dd
  e238d6:	b8 01 00 00 00       	mov    eax,0x1
  e238db:	eb 05                	jmp    e238e2
  e238dd:	b8 00 00 00 00       	mov    eax,0x0
  e238e2:	84 c0                	test   al,al
  e238e4:	74 1c                	je     e23902
  e238e6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e238ea:	ba 00 00 00 00       	mov    edx,0x0
  e238ef:	be 01 00 00 00       	mov    esi,0x1
  e238f4:	48 89 c7             	mov    rdi,rax
  e238f7:	e8 c8 3c 00 00       	call   e275c4
  e238fc:	e9 1e 02 00 00       	jmp    e23b1f
  e23901:	90                   	nop
  e23902:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23906:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  e23909:	85 c0                	test   eax,eax
  e2390b:	0f 8e 4e 01 00 00    	jle    e23a5f
  e23911:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23915:	8b 50 54             	mov    edx,DWORD PTR [rax+0x54]
  e23918:	48 8b 05 a9 ab 06 01 	mov    rax,QWORD PTR [rip+0x106aba9]        # 1e8e4c8
  e2391f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e23926:	89 d6                	mov    esi,edx
  e23928:	48 89 c7             	mov    rdi,rax
  e2392b:	e8 fe 7a 69 ff       	call   4bb42e
  e23930:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e23934:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e23939:	74 29                	je     e23964
  e2393b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2393f:	48 89 c7             	mov    rdi,rax
  e23942:	e8 83 65 69 ff       	call   4b9eca
  e23947:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e2394b:	8b 52 58             	mov    edx,DWORD PTR [rdx+0x58]
  e2394e:	39 d0                	cmp    eax,edx
  e23950:	75 12                	jne    e23964
  e23952:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e23956:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  e23959:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2395d:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e23960:	39 c2                	cmp    edx,eax
  e23962:	74 07                	je     e2396b
  e23964:	b8 01 00 00 00       	mov    eax,0x1
  e23969:	eb 05                	jmp    e23970
  e2396b:	b8 00 00 00 00       	mov    eax,0x0
  e23970:	84 c0                	test   al,al
  e23972:	74 10                	je     e23984
  e23974:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23978:	c7 40 54 00 00 00 00 	mov    DWORD PTR [rax+0x54],0x0
  e2397f:	e9 db 00 00 00       	jmp    e23a5f
  e23984:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23988:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e2398c:	3c 03                	cmp    al,0x3
  e2398e:	0f 85 cb 00 00 00    	jne    e23a5f
  e23994:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23998:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  e2399b:	85 c0                	test   eax,eax
  e2399d:	0f 8e bc 00 00 00    	jle    e23a5f
  e239a3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e239a7:	8b 80 88 00 00 00    	mov    eax,DWORD PTR [rax+0x88]
  e239ad:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e239b1:	8b 4a 1c             	mov    ecx,DWORD PTR [rdx+0x1c]
  e239b4:	89 c2                	mov    edx,eax
  e239b6:	c1 fa 1f             	sar    edx,0x1f
  e239b9:	f7 f9                	idiv   ecx
  e239bb:	89 d0                	mov    eax,edx
  e239bd:	85 c0                	test   eax,eax
  e239bf:	0f 85 9a 00 00 00    	jne    e23a5f
  e239c5:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  e239c9:	48 8d 4d c4          	lea    rcx,[rbp-0x3c]
  e239cd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e239d1:	48 89 ce             	mov    rsi,rcx
  e239d4:	48 89 c7             	mov    rdi,rax
  e239d7:	e8 d8 40 7b ff       	call   5d7ab4
  e239dc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e239e0:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  e239e4:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  e239e8:	48 89 ce             	mov    rsi,rcx
  e239eb:	48 89 c7             	mov    rdi,rax
  e239ee:	e8 97 c2 7d ff       	call   5ffc8a
  e239f3:	8b 4d b8             	mov    ecx,DWORD PTR [rbp-0x48]
  e239f6:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e239f9:	8b 5d c0             	mov    ebx,DWORD PTR [rbp-0x40]
  e239fc:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e239ff:	89 de                	mov    esi,ebx
  e23a01:	89 c7                	mov    edi,eax
  e23a03:	e8 79 33 6f ff       	call   516d81
  e23a08:	be 40 00 00 00       	mov    esi,0x40
  e23a0d:	89 c7                	mov    edi,eax
  e23a0f:	e8 c7 34 6f ff       	call   516edb
  e23a14:	89 c2                	mov    edx,eax
  e23a16:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23a1a:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  e23a1d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23a21:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e23a25:	0f be c0             	movsx  eax,al
  e23a28:	be 40 00 00 00       	mov    esi,0x40
  e23a2d:	89 c7                	mov    edi,eax
  e23a2f:	e8 20 3e 7b ff       	call   5d7854
  e23a34:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e23a38:	89 82 a4 00 00 00    	mov    DWORD PTR [rdx+0xa4],eax
  e23a3e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23a42:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e23a46:	0f be c0             	movsx  eax,al
  e23a49:	be 40 00 00 00       	mov    esi,0x40
  e23a4e:	89 c7                	mov    edi,eax
  e23a50:	e8 29 3e 7b ff       	call   5d787e
  e23a55:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e23a59:	89 82 a8 00 00 00    	mov    DWORD PTR [rdx+0xa8],eax
  e23a5f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23a63:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  e23a69:	83 f8 01             	cmp    eax,0x1
  e23a6c:	74 25                	je     e23a93
  e23a6e:	83 f8 01             	cmp    eax,0x1
  e23a71:	7f 06                	jg     e23a79
  e23a73:	85 c0                	test   eax,eax
  e23a75:	74 0e                	je     e23a85
  e23a77:	eb 42                	jmp    e23abb
  e23a79:	83 f8 02             	cmp    eax,0x2
  e23a7c:	74 23                	je     e23aa1
  e23a7e:	83 f8 03             	cmp    eax,0x3
  e23a81:	74 2c                	je     e23aaf
  e23a83:	eb 36                	jmp    e23abb
  e23a85:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23a89:	48 89 c7             	mov    rdi,rax
  e23a8c:	e8 ad 00 00 00       	call   e23b3e
  e23a91:	eb 28                	jmp    e23abb
  e23a93:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23a97:	48 89 c7             	mov    rdi,rax
  e23a9a:	e8 ad 0e 00 00       	call   e2494c
  e23a9f:	eb 1a                	jmp    e23abb
  e23aa1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23aa5:	48 89 c7             	mov    rdi,rax
  e23aa8:	e8 1b 38 00 00       	call   e272c8
  e23aad:	eb 0c                	jmp    e23abb
  e23aaf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23ab3:	48 89 c7             	mov    rdi,rax
  e23ab6:	e8 df 3b 00 00       	call   e2769a
  e23abb:	48 8d 55 c8          	lea    rdx,[rbp-0x38]
  e23abf:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  e23ac3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23ac7:	48 89 ce             	mov    rsi,rcx
  e23aca:	48 89 c7             	mov    rdi,rax
  e23acd:	e8 e2 3f 7b ff       	call   5d7ab4
  e23ad2:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  e23ad7:	74 2c                	je     e23b05
  e23ad9:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  e23adc:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  e23adf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23ae3:	41 b9 00 00 00 00    	mov    r9d,0x0
  e23ae9:	41 b8 00 00 00 00    	mov    r8d,0x0
  e23aef:	48 89 c6             	mov    rsi,rax
  e23af2:	48 8b 05 ef 8e 06 01 	mov    rax,QWORD PTR [rip+0x1068eef]        # 1e8c9e8
  e23af9:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e23b00:	e8 eb c6 81 ff       	call   6401f0
  e23b05:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23b09:	8b 80 88 00 00 00    	mov    eax,DWORD PTR [rax+0x88]
  e23b0f:	8d 50 01             	lea    edx,[rax+0x1]
  e23b12:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23b16:	89 90 88 00 00 00    	mov    DWORD PTR [rax+0x88],edx
  e23b1c:	eb 01                	jmp    e23b1f
  e23b1e:	90                   	nop
  e23b1f:	48 83 c4 58          	add    rsp,0x58
  e23b23:	5b                   	pop    rbx
  e23b24:	c9                   	leave
  e23b25:	c3                   	ret
